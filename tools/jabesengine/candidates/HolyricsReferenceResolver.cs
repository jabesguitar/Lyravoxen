using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Lyravoxen.Integration;

// Read-only, source-neutral reference candidate. Never creates or approves cues.
internal static class HolyricsReferenceResolver
{
    internal sealed record Query(string VideoId,string Title,string Artist,int? Hymn=null);
    internal sealed record Candidate(string Id,string Title,string Artist,string Author,
        string Binding,string VocalVideoId,string PlaybackVideoId,bool HasLinkedBacking,
        string[] Slides,string Order,string Key,double? Bpm)
    {
        public bool RequiresReview => true;
        public bool ProjectionAuthority => false;
        public bool TimingVerified => false;
    }
    internal sealed record Result(string Status,Candidate? Reference=null);
    private const string Fields="id,title,artist,author,note,copyright,extras,archived,streaming,linked_backing_track_file";
    private const int MaxResponse=2_000_000;
    private static string Str(JsonElement e,string key) =>
        e.ValueKind==JsonValueKind.Object && e.TryGetProperty(key,out var v)&&v.ValueKind==JsonValueKind.String?v.GetString()??"":"";
    private static string Norm(string s) =>
        Regex.Replace(new string(s.Normalize(NormalizationForm.FormD).Where(c=>CharUnicodeInfo.GetUnicodeCategory(c)!=UnicodeCategory.NonSpacingMark).ToArray()).ToLowerInvariant(),@"[^\p{L}\p{Nd}]+"," ").Trim();
    private static bool ValidId(string s)=>Regex.IsMatch(s??"",@"\A[A-Za-z0-9_-]{11}\z");
    internal static string VideoId(string s)
    {
        if(ValidId(s))return s;
        if(!Uri.TryCreate(s,UriKind.Absolute,out var u)||u.Scheme!="https"||!string.IsNullOrEmpty(u.UserInfo)||!u.IsDefaultPort)return "";
        string id="";
        if(u.Host=="youtu.be")id=u.AbsolutePath.Trim('/');
        else if(u.Host is "www.youtube.com" or "youtube.com" or "m.youtube.com" or "music.youtube.com")
        {
            if(u.AbsolutePath=="/watch"){
                var values=u.Query.TrimStart('?').Split('&').Where(x=>x.StartsWith("v=",StringComparison.Ordinal)).ToArray();
                if(values.Length==1)id=values[0][2..];
            }else if(u.AbsolutePath.StartsWith("/embed/",StringComparison.Ordinal))id=u.AbsolutePath[7..];
            else if(u.AbsolutePath.StartsWith("/shorts/",StringComparison.Ordinal))id=u.AbsolutePath[8..];
        }
        return ValidId(id)?id:"";
    }
    private static string Link(JsonElement row,string kind)
    {
        if(!row.TryGetProperty("streaming",out var stream)||stream.ValueKind!=JsonValueKind.Object||
           !stream.TryGetProperty(kind,out var item))return "";
        return VideoId(Str(item,"youtube"));
    }
    private static bool Archived(JsonElement r)=>r.TryGetProperty("archived",out var a)&&a.ValueKind!=JsonValueKind.False&&a.ValueKind!=JsonValueKind.Null;
    private static bool TitleMatches(JsonElement r,Query q)
    {
        var title=Norm(Str(r,"title"));
        return title==Norm(q.Title)||q.Hymn is int n&&(title==Norm($"Harpa Cristã {n} {q.Title}")||title==Norm($"{n} {q.Title}"));
    }
    private static bool CompositionMatches(JsonElement r,Query q)
    {
        var artist=Norm(q.Artist);
        if(artist.Length>0&&(Norm(Str(r,"artist"))==artist||Norm(Str(r,"author"))==artist))return true;
        if(q.Hymn is not int n||n<1||n>1000)return false;
        var evidence=Norm(Str(r,"title")+" "+Str(r,"note")+" "+Str(r,"copyright"));
        return Regex.IsMatch(evidence,@"\b(?:harpa(?: crista)?|hino)\s+"+n+@"\b");
    }
    private static int Strength(JsonElement r,Query q)
    {
        if(r.ValueKind!=JsonValueKind.Object||Archived(r)||!TitleMatches(r,q)||string.IsNullOrWhiteSpace(Str(r,"id")))return 0;
        var vocal=Link(r,"audio");var backing=Link(r,"backing_track");
        if(vocal==q.VideoId||backing==q.VideoId)return 2;
        return CompositionMatches(r,q)?1:0;
    }
    private static JsonElement Data(string json)
    {
        if(json.Length>MaxResponse)throw new JsonException("response limit");
        using var d=JsonDocument.Parse(json,new JsonDocumentOptions{MaxDepth=32});
        var r=d.RootElement;
        if(Str(r,"status") is not ("ok" or "success")||!r.TryGetProperty("data",out var data))throw new JsonException("api status");
        return data.Clone();
    }
    internal static async Task<Result> ResolveAsync(Query q,Func<string,object,CancellationToken,Task<string>> post,CancellationToken ct)
    {
        if(!ValidId(q.VideoId)||string.IsNullOrWhiteSpace(q.Title)||q.Title.Length>300||q.Artist.Length>300)return new("invalid_query");
        try{
            var data=Data(await post("SearchLyrics",new{text=q.Title,title=true,artist=false,note=false,lyrics=false,fields=Fields},ct));
            if(data.ValueKind!=JsonValueKind.Array||data.GetArrayLength()>500)return new("invalid_inventory");
            var ranked=data.EnumerateArray().Where(r=>r.ValueKind==JsonValueKind.Object)
                .Select(r=>(Row:r,Score:Strength(r,q))).Where(x=>x.Score>0).ToArray();
            if(ranked.Length==0)return new("not_found");
            int max=ranked.Max(x=>x.Score);
            var best=ranked.Where(x=>x.Score==max).ToArray();
            if(best.Length!=1)return new("ambiguous");
            string id=Str(best[0].Row,"id");
            if(id.Length>200)return new("invalid_id");
            var full=Data(await post("GetLyrics",new{id,fields=Fields+",slides,order,key,bpm"},ct));
            if(full.ValueKind!=JsonValueKind.Object||Str(full,"id")!=id||Strength(full,q)!=max)return new("binding_changed");
            if(!full.TryGetProperty("slides",out var slides)||slides.ValueKind!=JsonValueKind.Array||slides.GetArrayLength() is <1 or >500)return new("no_lyrics");
            var texts=slides.EnumerateArray().Select(x=>Str(x,"text")).ToArray();
            if(texts.Any(string.IsNullOrWhiteSpace)||texts.Sum(x=>x.Length)>100_000)return new("invalid_lyrics");
            double? bpm=full.TryGetProperty("bpm",out var b)&&b.ValueKind==JsonValueKind.Number&&b.TryGetDouble(out var value)&&double.IsFinite(value)&&value>0&&value<=400?value:null;
            return new("review",new Candidate(id,Str(full,"title"),Str(full,"artist"),Str(full,"author"),max==2?"video_binding":"composition_candidate",Link(full,"audio"),Link(full,"backing_track"),!string.IsNullOrWhiteSpace(Str(full,"linked_backing_track_file")),texts,Str(full,"order"),Str(full,"key"),bpm));
        }catch(OperationCanceledException) when(!ct.IsCancellationRequested){return new("unavailable");}
        catch(Exception e) when(e is JsonException or HttpRequestException or InvalidOperationException or ArgumentException or IOException){return new("unavailable");}
    }
}
