using System.Net.Http;
using System.Text.Json;
using Lyravoxen.Models;
using Lyravoxen.Services;
namespace Lyravoxen;

public partial class MainWindow
{
    private const string ChuvaClip389="VCYKcIphGb4";
    private static readonly HttpClient ClipHttp389=new(new HttpClientHandler{AllowAutoRedirect=false})
        { Timeout=TimeSpan.FromSeconds(8), MaxResponseContentBufferSize=65536 };
    private DateTime _clipRetry389;
    private Task<LyricsPreview?>? _clipTask389;
    private async Task<LyricsPreview?> OfficialText389(string id,string rejected)
    {
        if(id!="M0phH2a8iFw" || _aiPreparationMode==AiPreparationMode.Offline ||
           RecordingLyricsHoldStore.Shared.IsHeld(ChuvaClip389))return null;
        if(_clipTask389==null || (_clipTask389.IsCompleted && DateTime.UtcNow>=_clipRetry389)){
            _clipRetry389=DateTime.UtcNow.AddMinutes(30);
            _clipTask389=ReadOfficial389(_gospelStop.Token);
        }
        var candidate=await _clipTask389;
        if(candidate==null || RecordingLyricsHoldStore.Shared.IsHeld(ChuvaClip389) ||
           _aiPreparationMode==AiPreparationMode.Offline)return null;
        return AutomaticMusicPreparation.ReplacementCandidates(id,rejected,new[]{candidate}).SingleOrDefault();
    }
    private async Task<LyricsPreview?> ReadOfficial389(CancellationToken ct)
    {
        try {
            var key=LoadYouTubeDataApiKey();
            if(string.IsNullOrWhiteSpace(key))return null;
            using var request=new HttpRequestMessage(HttpMethod.Get,
                "https://www.googleapis.com/youtube/v3/videos?part=snippet&id="+ChuvaClip389+
                "&fields=items(id,snippet(title,channelTitle,description))");
            request.Headers.Add("X-Goog-Api-Key",key.Trim());
            using var response=await ClipHttp389.SendAsync(request,ct);
            AppLog.Info("V389 consulta direta do clipe oficial: HTTP "+(int)response.StatusCode);
            if(!response.IsSuccessStatusCode)return null;
            using var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            return ExtractOfficial389(json.RootElement);
        } catch(Exception ex) { AppLog.Info("V389 descrição indisponível: "+ex.GetType().Name); return null; }
    }
    internal static LyricsPreview? ExtractOfficial389(JsonElement root)
    {
        var items=root.GetProperty("items");
        if(items.GetArrayLength()!=1 || items[0].GetProperty("id").GetString()!=ChuvaClip389)return null;
        var snippet=items[0].GetProperty("snippet");
        var hint=KnownReferenceRecovery.For("M0phH2a8iFw")!;
        var channel=snippet.GetProperty("channelTitle").GetString()??"";
        var title=snippet.GetProperty("title").GetString()??"";
        if(!KnownReferenceRecovery.Matches(hint,hint.Title,channel) ||
           !YouTubeSungReferencePolicy.IsEligible(title,channel,"",hint.Title,hint.Artists[0]))return null;
        var lines=(snippet.GetProperty("description").GetString()??"").Replace("\r","").Split('\n');
        var start=Array.FindIndex(lines,x=>x.Trim().Equals("LETRA:",StringComparison.OrdinalIgnoreCase));
        if(start<0)return null;
        var block=lines.Skip(start+1).Select(x=>x.Trim()).TakeWhile(x=>!x.StartsWith('#') &&
            !x.Contains("://") && !x.StartsWith('@') && !x.Contains(':') && !x.StartsWith("---")).ToArray();
        if(block.Count(x=>x.Length>0)<8 || block.Length>180)return null;
        return KnownReferenceRecovery.Review(hint,hint.Title,hint.Artists[0],string.Join("\n",block));
    }
}
