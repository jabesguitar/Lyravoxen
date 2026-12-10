using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
namespace Lyravoxen.Services;
public sealed record SignedAlignmentEngineManifest(int SchemaVersion,string KeyId,string EngineId,string EngineVersion,string CodeSha256,string CodeLicenseSpdx,string CodeLicenseEvidenceSha256,string ModelId,string ModelRevision,string ModelSha256,string ModelLicenseSpdx,string ModelLicenseEvidenceSha256,bool SupportsSinging,bool SupportsReferenceLyrics,bool SupportsWordTimestamps,string[] Languages,DateTimeOffset NotBeforeUtc,DateTimeOffset ExpiresAtUtc,string ManifestId);
public sealed record SignedAlignmentEngineManifestEntry(SignedAlignmentEngineManifest Manifest,string SignatureBase64,string CodePayloadPath,string ModelPayloadPath);
/// <summary>Signed engine/model trust verifier. Public anchors must be provisioned by the host; absence or mismatch denies trust.</summary>
public sealed class SignedAlignmentEngineTrustProvider : IAlignmentEngineTrustProvider,IDisposable
{
 private readonly Dictionary<string,ECDsa> _keys=new(StringComparer.Ordinal);
 private readonly HashSet<string> _revoked;
 private readonly Dictionary<string,(SignedAlignmentEngineManifest Manifest,string CodeHash,string ModelHash)> _valid=new(StringComparer.OrdinalIgnoreCase);
 private bool _disposed;
 public SignedAlignmentEngineTrustProvider(IEnumerable<SignedAlignmentEngineManifestEntry> entries,IReadOnlyDictionary<string,string> anchors,IEnumerable<string>? revoked=null,DateTimeOffset? nowUtc=null)
 {
  ArgumentNullException.ThrowIfNull(entries);ArgumentNullException.ThrowIfNull(anchors);_revoked=new(revoked??Array.Empty<string>(),StringComparer.Ordinal);
  foreach(var a in anchors){if(string.IsNullOrWhiteSpace(a.Key)||string.IsNullOrWhiteSpace(a.Value)||_revoked.Contains(a.Key))continue;try{var b=Convert.FromBase64String(a.Value);var k=ECDsa.Create();k.ImportSubjectPublicKeyInfo(b,out var n);if(n!=b.Length){k.Dispose();continue;}_keys.Add(a.Key,k);}catch(Exception ex)when(ex is CryptographicException or FormatException or ArgumentException){}}
  var now=(nowUtc??DateTimeOffset.UtcNow).ToUniversalTime();var ambiguous=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  foreach(var e in entries){if(e?.Manifest is null||!Verify(e,now,out var ch,out var mh))continue;var id=e.Manifest.EngineId;if(ambiguous.Contains(id))continue;if(!_valid.TryAdd(id,(e.Manifest,ch,mh))){_valid.Remove(id);ambiguous.Add(id);}}
 }
 public bool IsTrusted(AlignmentEngineCapability c,string codeHash,string modelHash)
 {
  if(_disposed)throw new ObjectDisposedException(nameof(SignedAlignmentEngineTrustProvider));if(c is null||c.Languages is null||!_valid.TryGetValue(c.EngineId,out var v))return false;var m=v.Manifest;
  return c.EngineVersion==m.EngineVersion&&c.ModelId==m.ModelId&&c.ModelRevision==m.ModelRevision&&c.CodeLicenseSpdx==m.CodeLicenseSpdx&&c.ModelLicenseSpdx==m.ModelLicenseSpdx&&c.SupportsSinging==m.SupportsSinging&&c.SupportsReferenceLyrics==m.SupportsReferenceLyrics&&c.SupportsWordTimestamps==m.SupportsWordTimestamps&&m.Languages.Any(c.Languages.Contains)&&string.Equals(codeHash,v.CodeHash,StringComparison.OrdinalIgnoreCase)&&string.Equals(modelHash,v.ModelHash,StringComparison.OrdinalIgnoreCase);
 }
 public void Dispose(){if(_disposed)return;_disposed=true;foreach(var k in _keys.Values)k.Dispose();_keys.Clear();_valid.Clear();}
 private bool Verify(SignedAlignmentEngineManifestEntry e,DateTimeOffset now,out string ch,out string mh)
 {
  ch=mh="";var m=e.Manifest;if(m.SchemaVersion!=1||string.IsNullOrWhiteSpace(m.ManifestId)||string.IsNullOrWhiteSpace(m.EngineId)||string.IsNullOrWhiteSpace(m.EngineVersion)||string.IsNullOrWhiteSpace(m.ModelId)||string.IsNullOrWhiteSpace(m.ModelRevision)||string.IsNullOrWhiteSpace(m.KeyId)||_revoked.Contains(m.KeyId)||!_keys.TryGetValue(m.KeyId,out var key)||m.NotBeforeUtc>now||m.ExpiresAtUtc<=now||m.ExpiresAtUtc<=m.NotBeforeUtc||!License(m.CodeLicenseSpdx)||!License(m.ModelLicenseSpdx)||!AlignmentEvidenceValidator.IsSha256(m.CodeLicenseEvidenceSha256)||!AlignmentEvidenceValidator.IsSha256(m.ModelLicenseEvidenceSha256)||!AlignmentEvidenceValidator.IsSha256(m.CodeSha256)||!AlignmentEvidenceValidator.IsSha256(m.ModelSha256)||m.Languages is null||m.Languages.Length==0||!m.SupportsSinging||!m.SupportsReferenceLyrics||!m.SupportsWordTimestamps||string.IsNullOrWhiteSpace(e.SignatureBase64))return false;
  byte[] sig;try{sig=Convert.FromBase64String(e.SignatureBase64);}catch(FormatException){return false;}var payload=JsonSerializer.SerializeToUtf8Bytes(m);try{if(!key.VerifyData(payload,sig,HashAlgorithmName.SHA256))return false;}catch(CryptographicException){return false;}
  try{ch=Hash(e.CodePayloadPath);mh=Hash(e.ModelPayloadPath);return string.Equals(ch,m.CodeSha256,StringComparison.OrdinalIgnoreCase)&&string.Equals(mh,m.ModelSha256,StringComparison.OrdinalIgnoreCase);}catch(Exception ex)when(ex is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException or NotSupportedException){ch=mh="";return false;}
 }
 private static string Hash(string p){ArgumentException.ThrowIfNullOrWhiteSpace(p);return Directory.Exists(p)?WhisperXRuntimeAttestationValidator.ComputeDirectoryFingerprint(p).Sha256:WhisperXRuntimeAttestationValidator.ComputeFileSha256(p);}
 private static bool License(string? s)=>!string.IsNullOrWhiteSpace(s)&&!s.Equals("unknown",StringComparison.OrdinalIgnoreCase)&&!s.Equals("NOASSERTION",StringComparison.OrdinalIgnoreCase)&&!s.Equals("pending",StringComparison.OrdinalIgnoreCase);
}