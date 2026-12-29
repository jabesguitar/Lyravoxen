using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using Lyravoxen.Models;
namespace Lyravoxen.Services;

/// <summary>Build an isolated one-pair manifest from a validated reference
/// and explicitly associated local WAV files. Association is supplied by
/// the caller; a file hash alone cannot establish its YouTube origin.</summary>
internal static class AcousticPairManifest
{
    internal sealed class Lease : IDisposable
    {
        private readonly string _directory;
        internal string ManifestPath { get; }
        internal AcousticEditorStage.Request Request { get; }
        internal Lease(string directory,AcousticEditorStage.Request request)
        { _directory=directory;ManifestPath=Path.Combine(directory,"manifest.json");Request=request; }
        public void Dispose(){try{Directory.Delete(_directory,true);}catch(IOException){}catch(UnauthorizedAccessException){}}
    }
    private static string Hash(string p)
    {
        using var s=File.OpenRead(p);
        return Convert.ToHexString(SHA256.HashData(s)).ToLowerInvariant();
    }
    private static double CopyPcm(string input,string output)
    {
        if(!Path.IsPathFullyQualified(input))throw new InvalidDataException("absolute_audio_path_required");
        using(var src=new FileStream(input,FileMode.Open,FileAccess.Read,FileShare.Read))
        {
            if(src.Length<44||src.Length>60_000_000)throw new InvalidDataException("audio_size");
            using var dest=new FileStream(output,FileMode.CreateNew,FileAccess.Write,FileShare.None);
            src.CopyTo(dest);dest.Flush(true);
        }
        using var fs=File.OpenRead(output);
        using var r=new BinaryReader(fs);
        string Tag()=>System.Text.Encoding.ASCII.GetString(r.ReadBytes(4));
        if(Tag()!="RIFF"||r.ReadUInt32()!=fs.Length-8||Tag()!="WAVE")
            throw new InvalidDataException("riff");
        bool format=false;long samples=0;
        while(fs.Position+8<=fs.Length)
        {
            var tag=Tag();long length=r.ReadUInt32();long end=fs.Position+length;
            if(end+(length&1)>fs.Length)throw new InvalidDataException("chunk_size");
            if(tag=="fmt "){
                if(format||length<16||r.ReadUInt16()!=1||r.ReadUInt16()!=1||r.ReadUInt32()!=22050||
                   r.ReadUInt32()!=44100||r.ReadUInt16()!=2||r.ReadUInt16()!=16)throw new InvalidDataException("pcm_format");
                format=true;
            }else if(tag=="data"){
                if(!format||samples!=0||length%2!=0||length<12*22050||length>1200*22050)
                    throw new InvalidDataException("pcm_duration");
                samples=length/2;
            }
            fs.Position=end+(length&1);
        }
        if(!format||samples==0||fs.Position!=fs.Length)throw new InvalidDataException("pcm_data");
        return samples/22050d;
    }
    internal static Lease Create(string scratch,LibraryVideo reference,LibraryVideo target,SyncProfile profile,
        string referenceWav,string targetWav,double referenceDuration,double targetDuration,int linesPerSlide,
        bool authorizedAssociation)
    {
        if(!authorizedAssociation||!Regex.IsMatch(reference.VideoId,@"\A[A-Za-z0-9_-]{11}\z")||
           !Regex.IsMatch(target.VideoId,@"\A[A-Za-z0-9_-]{11}\z")||
           !double.IsFinite(referenceDuration)||!double.IsFinite(targetDuration))
            throw new InvalidDataException("association_required");
        var revision=AcousticEditorStage.Revision(target);
        var intervals=AcousticReferenceIntervals.Build(reference,target,profile,referenceDuration,linesPerSlide);
        if(intervals.Count==0)throw new InvalidDataException("reference_not_exact");
        Directory.CreateDirectory(scratch);
        var root=Path.Combine(Path.GetFullPath(scratch),"pair-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try{
            var rp=Path.Combine(root,"reference.wav");var tp=Path.Combine(root,"target.wav");
            double rd=CopyPcm(referenceWav,rp),td=CopyPcm(targetWav,tp);
            if(Math.Abs(rd-referenceDuration)>.5||Math.Abs(td-targetDuration)>.5||intervals.Any(x=>x.end>rd+.025))
                throw new InvalidDataException("duration_mismatch");
            string rh=Hash(rp),th=Hash(tp);
            if(rh==th)throw new InvalidDataException("same_audio");
            string ap=Path.Combine(root,"reference.json");
            File.WriteAllText(ap,AcousticReferenceIntervals.Encode(reference.VideoId,intervals));
            string ah=Hash(ap);
            var id=Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(reference.VideoId+"|"+target.VideoId+"|"+rh+"|"+th+"|"+ah))).ToLowerInvariant();
            if(revision!=AcousticEditorStage.Revision(target))throw new InvalidDataException("stale_target");
            var binding=new BlindPhraseReviewBridge.Binding(id,reference.VideoId,target.VideoId,th,ah,td);
            File.WriteAllText(Path.Combine(root,"manifest.json"),JsonSerializer.Serialize(new{
                authorized_local_inputs=true,pairs=new[]{new{pair_id=id,
                reference=new{video_id=reference.VideoId,wav="reference.wav",sha256=rh,annotations="reference.json",annotations_sha256=ah,duration_seconds=rd},
                target=new{video_id=target.VideoId,wav="target.wav",sha256=th,duration_seconds=td}}}}));
            return new Lease(root,new AcousticEditorStage.Request(revision,linesPerSlide,binding));
        }catch{try{Directory.Delete(root,true);}catch(IOException){}catch(UnauthorizedAccessException){}throw;}
    }
}
