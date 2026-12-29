using Lyravoxen.Models;

namespace Lyravoxen.Services;

// Exact target IDs select reviewed composition hints, never recording timing.
// External and native-library text candidates are review-only.
internal static class KnownReferenceRecovery
{
    internal sealed record Hint(string Title,string[] Titles,string[] Artists);
    internal static Hint? For(string videoId)=>videoId switch {
        "M0phH2a8iFw"=>new("Chuva de Verão",new[]{"Chuva de Verão","Chuvas de Verão"},new[]{"Cícero Nogueira","José Cícero Gomes Nogueira","Cícero Nogueira Oficial"}),
        "4zIwbXuygkY"=>new("Face a Face",new[]{"Face a Face","Face a Face (Harpa 118)","Harpa Cristã 118 - Face a Face"},new[]{"Coral Orlando V.N.","Coral Orlando","Harpa Cristã"}),
        _=>null
    };
    internal static bool Matches(Hint hint,string title,string artist)=>
        hint.Titles.Any(x=>LyricsPreviewService.Normalize(x)==LyricsPreviewService.Normalize(title))&&
        hint.Artists.Any(x=>LyricsPreviewService.Normalize(x)==LyricsPreviewService.Normalize(artist));
    static string Key(string s)=>System.Text.RegularExpressions.Regex.Replace(s.Normalize(System.Text.NormalizationForm.FormKC).ToLowerInvariant(),@"\s+"," ").Trim();
    internal static LyricsPreview? Review(Hint hint,string title,string artist,string text,string rejected="")
    {
        if(!Matches(hint,title,artist)||string.IsNullOrWhiteSpace(text)||text.Length>100000||
            !LyricsTextCleaner.LooksLikeLyrics(text)||(!string.IsNullOrWhiteSpace(rejected)&&Key(text)==Key(rejected)))return null;
        return new LyricsPreview{Availability=LyricsAvailability.PlainOnly,FoundTrack=title,FoundArtist=artist,
            ArtistMatches=false,PlainText=text.Trim(),Preview=LyricsPreviewService.FirstLines(text.Split('\n')),
            SourceVideoId="",CueCount=0,MatchScore=0,MatchMargin=0};
    }
    internal static LyricsPreview? FromLibrary(Hint hint,IEnumerable<LibraryVideo> records,Func<LibraryVideo,bool> blocked,string rejected="")
    {
        var candidates=records.Where(x=>!blocked(x)).Select(x=>Review(hint,x.TrackName,x.Artist,x.FullLyrics??"",rejected))
            .Where(x=>x is not null).Cast<LyricsPreview>().ToArray();
        // Conflicting texts do not become automatic decisions.
        if(candidates.Select(x=>Key(x.PlainText)).Distinct(StringComparer.Ordinal).Count()>1)return null;
        return candidates.FirstOrDefault();
    }
}
