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
