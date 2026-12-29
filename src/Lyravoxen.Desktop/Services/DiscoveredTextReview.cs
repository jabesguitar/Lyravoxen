using System.IO;
using System.Net.Http;
using System.Text.Json;
namespace Lyravoxen.Services;

// The discovery worker returns only metadata. Exact record lookup supplies
// a reviewable text, never a timeline, automatic identity, or projection.
internal static class DiscoveredTextReview
{
    static readonly HttpClient Http=new(new HttpClientHandler{AllowAutoRedirect=false}){Timeout=TimeSpan.FromSeconds(8)};
    internal static LyricsPreview? Parse(string json,long id,string title,string artist)
    {
        try{
            if(id<=0||json.Length>200000||string.IsNullOrWhiteSpace(title)||string.IsNullOrWhiteSpace(artist))return null;
            using var doc=JsonDocument.Parse(json);var r=doc.RootElement;
            if(r.ValueKind!=JsonValueKind.Object||r.EnumerateObject().Select(x=>x.Name).Distinct(StringComparer.Ordinal).Count()!=r.EnumerateObject().Count())return null;
            string S(string k)=>r.TryGetProperty(k,out var v)&&v.ValueKind==JsonValueKind.String?v.GetString()??"":"";
            if(!r.TryGetProperty("id",out var rid)||!rid.TryGetInt64(out var actual)||actual!=id||
               !r.TryGetProperty("instrumental",out var ins)||ins.ValueKind!=JsonValueKind.False||
               LyricsPreviewService.Normalize(S("trackName"))!=LyricsPreviewService.Normalize(title)||
               LyricsPreviewService.Normalize(S("artistName"))!=LyricsPreviewService.Normalize(artist))return null;
            string text=S("plainLyrics");
            if(text.Length>100000||!LyricsTextCleaner.LooksLikeLyrics(text))return null;
            return new LyricsPreview{Availability=LyricsAvailability.PlainOnly,FoundTrack=title,FoundArtist=artist,
                PlainText=text.Trim(),Preview=LyricsPreviewService.FirstLines(text.Split('\n')),ArtistMatches=false,
                SourceVideoId="",CueCount=0,MatchScore=0,MatchMargin=0};
        }catch(Exception e) when(e is JsonException or InvalidOperationException or ArgumentException){return null;}
    }
    internal static async Task<LyricsPreview?> FetchAsync(GospelDiscoveryProcess.Candidate c,CancellationToken ct)
    {
        if(c.Kind!="lyrics_candidates"||c.CatalogueId<=0||!c.HasPlain||c.Instrumental)return null;
        try{
            using var req=new HttpRequestMessage(HttpMethod.Get,"https://lrclib.net/api/get/"+c.CatalogueId.ToString(System.Globalization.CultureInfo.InvariantCulture));
            req.Headers.UserAgent.ParseAdd("Lyravoxen/1.0");
            using var response=await Http.SendAsync(req,HttpCompletionOption.ResponseHeadersRead,ct);
            if(!response.IsSuccessStatusCode||response.Content.Headers.ContentLength>200000)return null;
            await using var stream=await response.Content.ReadAsStreamAsync(ct);
            using var mem=new MemoryStream();var buffer=new byte[4096];
            int n;while((n=await stream.ReadAsync(buffer.AsMemory(),ct))>0){if(mem.Length+n>200000)return null;mem.Write(buffer,0,n);}
            return Parse(System.Text.Encoding.UTF8.GetString(mem.ToArray()),c.CatalogueId,c.Title,c.Artist);
        }catch(Exception e) when(e is HttpRequestException or OperationCanceledException or IOException){return null;}
    }
}
