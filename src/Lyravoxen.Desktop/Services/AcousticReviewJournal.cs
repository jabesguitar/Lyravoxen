using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using Lyravoxen.Models;
namespace Lyravoxen.Services;

// Local immutable review receipt journal. A journal never constitutes acoustic
// approval, changes the catalogue or authorizes automatic projection.
internal static class AcousticReviewJournal
{
    private const int Limit=8*1024*1024;
    private sealed record Evidence(int Version,AcousticEditorStage.Request Request,string Receipt);
    internal static string Preserve(string directory,LibraryVideo current,AcousticEditorStage.Request request,string receipt)
    {
        var stage=AcousticEditorStage.Prepare(current,request,receipt);
        if(!stage.Ready)throw new InvalidDataException(stage.Reason);
        var bytes=JsonSerializer.SerializeToUtf8Bytes(new Evidence(1,request,receipt));
        if(bytes.Length>Limit)throw new InvalidDataException("journal_limit");
        Directory.CreateDirectory(directory);
        string path=Path.Combine(directory,"acoustic-review-v1-"+Convert.ToHexString(SHA256.HashData(bytes))+".json");
        if(File.Exists(path)){Verify(path,bytes);return path;}
        if(Directory.EnumerateFiles(directory,"acoustic-review-v1-*.json").Take(2000).Count()>=2000)
            throw new InvalidDataException("journal_full");
        string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            using(var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None,65536,FileOptions.WriteThrough))
            {output.Write(bytes);output.Flush(true);}
            try{File.Move(temp,path);}catch(IOException) when(File.Exists(path)){Verify(path,bytes);}
            return path;
        }finally{if(File.Exists(temp))File.Delete(temp);}
    }
    // Partial evidence is immutable and deliberately not an editor draft.
    // The existing full-coverage journal and its reader remain unchanged.
    internal static string PreservePartial(string directory,LibraryVideo current,AcousticEditorStage.Request request,string receipt)
    {
        if(current.VideoId!=request.Binding.TargetId||AcousticEditorStage.Revision(current)!=request.Revision)
            throw new InvalidDataException("stale_partial_binding");
        var canonical=AcousticEditorStage.Canonical(current,request.LinesPerSlide);
        var check=BlindPhraseReviewBridge.Build(receipt,request.Binding,canonical,current.Cues);
        if(!check.Accepted||check.Missing<=0||check.Drafts.Count==0)
            throw new InvalidDataException("not_useful_partial");
        var bytes=JsonSerializer.SerializeToUtf8Bytes(new Evidence(2,request,receipt));
        if(bytes.Length>Limit)throw new InvalidDataException("partial_limit");
        directory=Path.Combine(directory,"PartialEvidence");
        Directory.CreateDirectory(directory);
        var path=Path.Combine(directory,"acoustic-partial-v2-"+Convert.ToHexString(SHA256.HashData(bytes))+".json");
        void VerifyPartial(){
            var info=new FileInfo(path);
            if(info.Length!=bytes.Length||!File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes))
                throw new InvalidDataException("partial_collision");
        }
        if(File.Exists(path)){VerifyPartial();return path;}
        if(Directory.EnumerateFiles(directory,"acoustic-partial-v2-*.json").Take(2000).Count()>=2000)
            throw new InvalidDataException("partial_full");
        string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            using(var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None,65536,FileOptions.WriteThrough))
            {output.Write(bytes);output.Flush(true);}
            try{File.Move(temp,path);}catch(IOException) when(File.Exists(path)){VerifyPartial();}
            return path;
        }finally{if(File.Exists(temp))File.Delete(temp);}
    }
    // V2 recovery is review-only, never an editor draft or projection authority.
    internal static BlindPhraseReviewBridge.Result OpenPartial(string path,LibraryVideo current,AcousticEditorStage.Request expected)
    {
        static BlindPhraseReviewBridge.Result Reject(string reason)=>new(false,reason,Array.Empty<LyricCue>(),0,0);
        try{
            if(current is null||expected is null||expected.Binding is null||
               !string.Equals(current.VideoId,expected.Binding.TargetId,StringComparison.Ordinal)||
               !string.Equals(AcousticEditorStage.Revision(current),expected.Revision,StringComparison.Ordinal))
                return Reject("stale_partial_binding");
            using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
            if(stream.Length<=0||stream.Length>Limit)return Reject("partial_size");
            var bytes=new byte[(int)stream.Length];stream.ReadExactly(bytes);
            if(stream.ReadByte()!=-1)return Reject("partial_changed");
            string filename="acoustic-partial-v2-"+Convert.ToHexString(SHA256.HashData(bytes))+".json";
            if(!string.Equals(Path.GetFileName(path),filename,StringComparison.Ordinal))return Reject("partial_digest");
            var e=JsonSerializer.Deserialize<Evidence>(bytes);
            if(e is null||e.Version!=2||e.Request!=expected)return Reject("partial_binding");
            var canonical=AcousticEditorStage.Canonical(current,expected.LinesPerSlide);
            var result=BlindPhraseReviewBridge.Build(e.Receipt,expected.Binding,canonical,current.Cues);
            if(!result.Accepted||result.Missing<=0||result.Drafts.Count==0)return Reject("partial_not_admissible");
            if(!string.Equals(AcousticEditorStage.Revision(current),expected.Revision,StringComparison.Ordinal))
                return Reject("stale_partial_binding");
            return result;
        }catch(Exception ex) when(ex is IOException or InvalidDataException or UnauthorizedAccessException or JsonException or ArgumentException)
        {return Reject("partial_unavailable_or_invalid");}
    }
    private static byte[] Read(string path)
    {
        using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(stream.Length<=0||stream.Length>Limit)throw new InvalidDataException("journal_size");
        var bytes=new byte[(int)stream.Length];stream.ReadExactly(bytes);
        if(stream.ReadByte()!=-1)throw new InvalidDataException("journal_changed");
        string expected="acoustic-review-v1-"+Convert.ToHexString(SHA256.HashData(bytes))+".json";
        if(!string.Equals(Path.GetFileName(path),expected,StringComparison.Ordinal))throw new InvalidDataException("journal_digest");
        return bytes;
    }
    private static void Verify(string path,byte[] expected)
    {if(!Read(path).AsSpan().SequenceEqual(expected))throw new InvalidDataException("journal_collision");}
    internal static AcousticEditorStage.Result Open(string path,LibraryVideo current,AcousticEditorStage.Request expected)
    {
        try{
            var e=JsonSerializer.Deserialize<Evidence>(Read(path));
            if(e is null||e.Version!=1||e.Request!=expected)return new(false,"journal_binding",null);
            return AcousticEditorStage.Prepare(current,expected,e.Receipt);
        }catch(Exception ex) when(ex is IOException or InvalidDataException or UnauthorizedAccessException or JsonException or ArgumentException)
        {return new(false,"journal_unavailable_or_invalid",null);}
    }
}
