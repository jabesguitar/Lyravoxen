using Lyravoxen.Models;
using Lyravoxen.Services;
internal static class InstrumentalPlaybackCandidatePipelineTests
{
 public static void Run()
 {
  var path=Path.Combine(Path.GetTempPath(),"lyravoxen-14g3efg-"+Guid.NewGuid().ToString("N")+".wav");
  const int rate=22050,seconds=8;var frames=rate*seconds;var bytes=frames*sizeof(short);
  using(var stream=File.Create(path))using(var w=new BinaryWriter(stream)){w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));w.Write(36+bytes);w.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));w.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));w.Write(16);w.Write((short)1);w.Write((short)1);w.Write(rate);w.Write(rate*sizeof(short));w.Write((short)2);w.Write((short)16);w.Write(System.Text.Encoding.ASCII.GetBytes("data"));w.Write(bytes);for(int i=0;i<frames;i++){double t=i/(double)rate;double s=.3*Math.Sin(2*Math.PI*220*t)+.2*Math.Sin(2*Math.PI*277.18*t);w.Write((short)Math.Clamp((int)(s*short.MaxValue),short.MinValue,short.MaxValue));}}
  try{
   var options=new TemporalChromaFeatureExtractor.Options(SampleRate:11025,FftSize:2048,HopSize:512,MaximumFrames:512);
   var result=InstrumentalPlaybackCandidatePipeline.Create(path,true,options);
   Check(result.Success&&result.Status=="candidate_needs_review"&&result.Identity is not null&&result.Sequence is not null&&result.Sequence.RecordingId==result.Identity.RecordingId&&result.Sequence.AudioSha256==result.Identity.AudioSha256,"14G.3E pipeline valida origem, identidade, hash e sequência cromática (WAV sintético)");
   Check(!InstrumentalPlaybackCandidatePipeline.Create(path,false,options).Success,"14G.3E bloqueia ausência de confirmação explícita");
   var source=new RecordingAudioSourceDescriptor(RecordingAudioSourceKind.InstrumentalStemFile,"test-source","synthetic fixture only",true);
   var missingMap=VocalInstrumentalEvidenceGate.Evaluate(null,source,null,result.Sequence,null);
   Check(!missingMap.IsCandidate&&!missingMap.CanProject&&missingMap.ReasonCode=="map_map_missing","14G.3G abstém sem mapa validado e nunca projeta");
   var mix=VocalInstrumentalEvidenceGate.Evaluate(null,source with{Kind=RecordingAudioSourceKind.SystemPlaybackMix},null,result.Sequence,null);
   Check(!mix.IsCandidate&&mix.ReasonCode.Contains("system_playback_mix"),"14G.3G rejeita loopback/mix");
   var unknown=VocalInstrumentalEvidenceGate.Evaluate(null,source with{Kind=RecordingAudioSourceKind.Unknown},null,result.Sequence,null);
   Check(!unknown.IsCandidate&&unknown.ReasonCode.Contains("recording_source_unknown"),"14G.3G rejeita origem desconhecida");
   var changed=File.ReadAllBytes(path);changed[^1]^=1;File.WriteAllBytes(path,changed);
   var stale=PlaybackChromaFrameSequenceFactory.Create(path,result.Identity,options);
   Check(!stale.Success&&stale.ReasonCode=="playback_audio_hash_mismatch","14G.3F rejeita arquivo alterado após emissão da identidade");
  }finally{try{File.Delete(path);}catch{}}
 }
 private static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Console.WriteLine("PASS: "+message);}
}