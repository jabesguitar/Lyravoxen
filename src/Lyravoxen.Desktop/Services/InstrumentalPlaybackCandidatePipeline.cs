using Lyravoxen.Models;
namespace Lyravoxen.Services;
/// <summary>Candidate-only local instrumental file to verified chroma pipeline. Never captures live audio or projects cues.</summary>
public static class InstrumentalPlaybackCandidatePipeline
{
 public sealed record Result(bool Success,string Status,string ReasonCode,VocalToInstrumentalRecordingIdentity? Identity,RecordingAudioSourceDescriptor? Source,VocalToInstrumentalOccurrenceAssociator.FrameSequence? Sequence,ChromaExtractionProvenance? ExtractionProvenance,int FrameCount);
 public static Result Create(string? audioPath,bool userConfirmedInstrumentalOnly,TemporalChromaFeatureExtractor.Options? options=null,CancellationToken cancellationToken=default)
 {
  var candidate=InstrumentalFileCandidateService.Create(audioPath,userConfirmedInstrumentalOnly,cancellationToken);
  if(!candidate.Success||candidate.Identity is null||candidate.Source is null)return Fail(candidate.ReasonCode);
  var source=RecordingSourceProvenance.Validate(candidate.Source,VocalToInstrumentalRecordingRole.InstrumentalPlayback);
  if(!source.IsValid||!source.CanBeInstrumentalPlayback)return Fail("instrumental_provenance_"+source.ReasonCode);
  var chroma=PlaybackChromaFrameSequenceFactory.Create(audioPath,candidate.Identity,options,cancellationToken);
  if(!chroma.Success||chroma.Sequence is null||chroma.ExtractionProvenance is null)return Fail(chroma.ReasonCode);
  if(chroma.Sequence.RecordingId!=candidate.Identity.RecordingId||!string.Equals(chroma.Sequence.AudioSha256,candidate.Identity.AudioSha256,StringComparison.OrdinalIgnoreCase))return Fail("instrumental_sequence_identity_mismatch");
  return new Result(true,"candidate_needs_review","instrumental_playback_chroma_candidate_created",candidate.Identity,candidate.Source,chroma.Sequence,chroma.ExtractionProvenance,chroma.FrameCount);
 }
 private static Result Fail(string reason)=>new(false,"blocked",reason,null,null,null,null,0);
}