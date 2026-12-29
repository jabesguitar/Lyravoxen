using System.IO;
using System.Security.Cryptography;
using System.Text;
namespace Lyravoxen.Services;
public enum SingingCorpusSplit { Train, Calibration, Holdout }
public sealed record SingingCorpusAnnotation(string AnnotatorId,string AnnotationRevision,string RelativePath,string Sha256,bool IsAdjudicated);
public sealed record AuthorizedSingingCorpusEntry(string RecordingId,string SongIdentity,string ArrangementIdentity,string RelativeVocalAudioPath,string VocalAudioSha256,string RelativeInstrumentalAudioPath,string InstrumentalAudioSha256,string RelativeLyricsPath,string LyricsSha256,string RightsReference,string ConsentReference,SingingCorpusSplit Split,IReadOnlyList<SingingCorpusAnnotation> Annotations)
{
 public string? RightsEvidencePath { get; init; }
 public string? RightsEvidenceSha256 { get; init; }
 public string? ConsentEvidencePath { get; init; }
 public string? ConsentEvidenceSha256 { get; init; }
}
public sealed record AuthorizedSingingCorpusManifest(int SchemaVersion,string LanguageTag,string Owner,DateTimeOffset CreatedAtUtc,IReadOnlyList<AuthorizedSingingCorpusEntry> Recordings);
public sealed record AuthorizedSingingCorpusValidation(bool IsValid,IReadOnlyList<string> Errors);
/// <summary>Validates consented vocal/instrumental pairs, literal lyric assets, independent annotations and leakage-free song-level partitions. It does not validate musical accuracy.</summary>
public static class AuthorizedSingingCorpusManifestValidator
{
 public static AuthorizedSingingCorpusValidation Validate(AuthorizedSingingCorpusManifest manifest,string rootPath)
 {
  ArgumentNullException.ThrowIfNull(manifest);var errors=new List<string>();
  if(manifest.SchemaVersion is not (1 or 2))errors.Add("schema_version_unsupported");
  if(manifest.LanguageTag!="pt-BR")errors.Add("language_must_be_pt_br");
  if(string.IsNullOrWhiteSpace(manifest.Owner)||manifest.CreatedAtUtc==default)errors.Add("manifest_owner_or_date_missing");
  if(manifest.Recordings is null||manifest.Recordings.Count<3){errors.Add("minimum_three_recordings_required");return new(false,errors);}
  string root;try{root=Path.TrimEndingDirectorySeparator(Path.GetFullPath(rootPath));if(!Directory.Exists(root)||(File.GetAttributes(root)&FileAttributes.ReparsePoint)!=0){errors.Add("corpus_root_invalid");return new(false,errors);}}catch(Exception ex)when(ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException){errors.Add("corpus_root_invalid");return new(false,errors);}
  var prefix=root+Path.DirectorySeparatorChar;var cmp=OperatingSystem.IsWindows()?StringComparison.OrdinalIgnoreCase:StringComparison.Ordinal;
  var ids=new HashSet<string>(StringComparer.Ordinal);var songSplits=new Dictionary<string,SingingCorpusSplit>(StringComparer.OrdinalIgnoreCase);var paths=new HashSet<string>(OperatingSystem.IsWindows()?StringComparer.OrdinalIgnoreCase:StringComparer.Ordinal);var hashes=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  // Legal evidence can be shared across recordings/roles; audio, lyrics and independent
  // annotation assets cannot masquerade as permission documents (in either traversal order).
  var evidencePaths=new HashSet<string>(paths.Comparer);
  var evidenceHashes=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  foreach(var item in manifest.Recordings)
  {
   if(item is null){errors.Add("recording_entry_null");continue;}
   if(string.IsNullOrWhiteSpace(item.RecordingId)||!ids.Add(item.RecordingId)||string.IsNullOrWhiteSpace(item.SongIdentity)||string.IsNullOrWhiteSpace(item.ArrangementIdentity)){errors.Add("recording_identity_invalid_or_duplicate");continue;}
   if(!Enum.IsDefined(typeof(SingingCorpusSplit),item.Split))errors.Add("recording_split_invalid");
   if(songSplits.TryGetValue(item.SongIdentity,out var prior)&&prior!=item.Split)errors.Add("song_identity_leaks_across_splits");else songSplits[item.SongIdentity]=item.Split;
   if(string.IsNullOrWhiteSpace(item.RightsReference)||string.IsNullOrWhiteSpace(item.ConsentReference))errors.Add("rights_or_consent_reference_missing");
   var annotationIds=new HashSet<string>(StringComparer.OrdinalIgnoreCase);var adjudicators=0;
   if(item.Annotations is null){errors.Add("annotations_missing");continue;}
   foreach(var a in item.Annotations)
   {
    if(a is null||string.IsNullOrWhiteSpace(a.AnnotatorId)||string.IsNullOrWhiteSpace(a.AnnotationRevision)||!annotationIds.Add(a.AnnotatorId)||!AlignmentEvidenceValidator.IsSha256(a.Sha256)){errors.Add("annotation_identity_or_hash_invalid");continue;}
    if(a.IsAdjudicated)adjudicators++;
   }
   var independentCount=item.Annotations.Count(a=>a is not null&&!a.IsAdjudicated&&!string.IsNullOrWhiteSpace(a.AnnotatorId));if(independentCount<2||adjudicators!=1)errors.Add("two_independent_annotations_and_one_adjudication_required");
   var assets=new[]{(item.RelativeVocalAudioPath,item.VocalAudioSha256,"vocal"),(item.RelativeInstrumentalAudioPath,item.InstrumentalAudioSha256,"instrumental"),(item.RelativeLyricsPath,item.LyricsSha256,"lyrics")};
   foreach(var asset in assets)ValidateAsset(asset.Item1,asset.Item2,asset.Item3);
   foreach(var a in item.Annotations)if(a is not null)ValidateAsset(a.RelativePath,a.Sha256,"annotation");
   var rightsConsentEvidenceProvided =
    !string.IsNullOrWhiteSpace(item.RightsEvidencePath) ||
    !string.IsNullOrWhiteSpace(item.RightsEvidenceSha256) ||
    !string.IsNullOrWhiteSpace(item.ConsentEvidencePath) ||
    !string.IsNullOrWhiteSpace(item.ConsentEvidenceSha256);
   if(manifest.SchemaVersion>=2 && (!AlignmentEvidenceValidator.IsSha256(item.RightsEvidenceSha256) ||
       !AlignmentEvidenceValidator.IsSha256(item.ConsentEvidenceSha256) ||
       string.IsNullOrWhiteSpace(item.RightsEvidencePath) ||
       string.IsNullOrWhiteSpace(item.ConsentEvidencePath)))
    errors.Add("rights_consent_evidence_binding_missing");
   if(rightsConsentEvidenceProvided)
   {
    ValidateAsset(item.RightsEvidencePath ?? string.Empty,item.RightsEvidenceSha256 ?? string.Empty,"rights_evidence");
    ValidateAsset(item.ConsentEvidencePath ?? string.Empty,item.ConsentEvidenceSha256 ?? string.Empty,"consent_evidence");
   }
   void ValidateAsset(string relative,string expected,string label)
   {
    if(string.IsNullOrWhiteSpace(relative)||Path.IsPathRooted(relative)||!AlignmentEvidenceValidator.IsSha256(expected)){errors.Add(label+"_path_or_hash_invalid");return;}
    var segments=relative.Replace('\\','/').Split('/');
    if(segments.Any(s=>string.IsNullOrWhiteSpace(s)||s=="."||s==".."||s.Contains(':')||s.IndexOfAny(Path.GetInvalidFileNameChars())>=0)){errors.Add(label+"_path_traversal");return;}
    try
    {
     var full=Path.GetFullPath(Path.Combine(new[]{root}.Concat(segments).ToArray()));if(!full.StartsWith(prefix,cmp)){errors.Add(label+"_path_escapes_root");return;}
     var current=root;for(var i=0;i<segments.Length;i++){current=Path.Combine(current,segments[i]);var attr=File.GetAttributes(current);if((attr&FileAttributes.ReparsePoint)!=0){errors.Add(label+"_symlink_rejected");return;}if(i==segments.Length-1?!File.Exists(current):!Directory.Exists(current)){errors.Add(label+"_file_missing");return;}}
     var isPermission=label is "rights_evidence" or "consent_evidence";
     if(isPermission ? paths.Contains(full) : evidencePaths.Contains(full)||!paths.Add(full)){errors.Add("corpus_asset_path_reused");return;}
     if(isPermission)evidencePaths.Add(full);
     using var stream=new FileStream(full,FileMode.Open,FileAccess.Read,FileShare.Read);
     if(isPermission&&stream.Length==0){errors.Add(label+"_asset_empty");return;}
     var actual=Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();if(!string.Equals(actual,expected,StringComparison.OrdinalIgnoreCase)){errors.Add(label+"_hash_mismatch");return;}
     if(isPermission)
     {
      if(hashes.Contains(actual))errors.Add(label+"_duplicate_content_hash");
      evidenceHashes.Add(actual);
     }
     else if(evidenceHashes.Contains(actual)||!hashes.Add(actual))errors.Add(label+"_duplicate_content_hash");
     if(label=="lyrics"){var text=File.ReadAllText(full,new UTF8Encoding(false,true));if(string.IsNullOrWhiteSpace(text))errors.Add("lyrics_asset_empty");}
    }
    catch(Exception ex)when(ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException or DecoderFallbackException){errors.Add(label+"_asset_unreadable");}
   }
  }
  if(songSplits.Count<3)errors.Add("three_distinct_song_identities_required");
  foreach(var split in Enum.GetValues<SingingCorpusSplit>())if(!songSplits.Values.Contains(split))errors.Add("partition_missing_"+split.ToString().ToLowerInvariant());
  return new(errors.Count==0,errors.Distinct(StringComparer.Ordinal).ToArray());
 }
}
