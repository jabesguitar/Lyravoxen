using Lyravoxen.Models;
using Lyravoxen.Services;
namespace Lyravoxen;

public partial class MainWindow
{
    // No Holyrics, WAV, player or projection dependency. Never writes the library.
    private async Task<LyricsPreview?> RecoverKnownReferenceAsync(string videoId,LibraryVideo video,LyricsPreview previous)
    {
        var hint=KnownReferenceRecovery.For(videoId);
        if(hint is null)return previous;
        var rejected=CurrentRecordingLyricsHeld?video.FullLyrics??"":"";
        var verified=KnownReferenceRecovery.Review(hint,previous.FoundTrack,previous.FoundArtist,previous.PlainText,rejected);
        if(verified is not null)return verified;
        var local=KnownReferenceRecovery.FromLibrary(hint,_library.SelectMany(f=>f.Videos).Where(v=>!ReferenceEquals(v,video)),
            v=>IsRecordingLyricsHeld(v),rejected);
        if(local is not null)return local;
        if(await OfficialText389(videoId,rejected) is {} official)return official;
        if(_aiPreparationMode==AiPreparationMode.Offline||string.IsNullOrWhiteSpace(_lyricSources.VagalumeKey))return null;
        // At most two requests using known title/artist variants. Do not ask for a new key.
        foreach(var pair in new[]{(hint.Title,hint.Artists[0]),(videoId=="M0phH2a8iFw"?hint.Titles[1]:hint.Title,videoId=="M0phH2a8iFw"?hint.Artists[0]:hint.Artists[^1])}){
            var candidate=await VagalumeLyricsService.FetchAsync(pair.Item1,pair.Item2,_lyricSources.VagalumeKey);
            if(candidate.Found&&KnownReferenceRecovery.Review(hint,candidate.Track,candidate.Artist,candidate.Text,rejected) is {} review)return review;
        }
        return null;
    }
}
