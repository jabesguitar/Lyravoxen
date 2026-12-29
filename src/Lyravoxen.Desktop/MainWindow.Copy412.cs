using Lyravoxen.Services;using Lyravoxen.Models;using Lyravoxen.Integration;
namespace Lyravoxen;
public partial class MainWindow
{
    private void CopyNext412(object sender,System.Windows.RoutedEventArgs e){
        var url=_nextVideoUrl??_nextOfflineVideo?.Url??"";
        var id=YouTubeLink.TryGetVideoId(url);
        var song=_nextOfflineVideo??(string.IsNullOrWhiteSpace(id)?null:
            _library.SelectMany(f=>f.Videos).FirstOrDefault(x=>x.VideoId==id)??_permanentLyrics?.Find(id,url));
        var panel=new System.Windows.Controls.StackPanel{Margin=new System.Windows.Thickness(14)};
        var dialog=new System.Windows.Window{Owner=this,Content=panel,Width=460,SizeToContent=System.Windows.SizeToContent.Height,
            Background=Hex("#0B2548"),WindowStartupLocation=System.Windows.WindowStartupLocation.CenterOwner,Title="Selecionar e copiar • Ctrl+C"};
        System.Windows.Automation.AutomationProperties.SetAutomationId(dialog,"CopyDialog415");
        void Field(string label,string? value){
            if(string.IsNullOrWhiteSpace(value))return;
            panel.Children.Add(new System.Windows.Controls.TextBlock{Text=label,Foreground=Hex("#9DD9F5"),Margin=new System.Windows.Thickness(2,5,0,2)});
            var box=new System.Windows.Controls.TextBox{Text=value,IsReadOnly=true,TextWrapping=System.Windows.TextWrapping.Wrap,
                MaxHeight=85,VerticalScrollBarVisibility=System.Windows.Controls.ScrollBarVisibility.Auto};
            box.GotKeyboardFocus+=(_,_)=>box.SelectAll();
            panel.Children.Add(box);
        }
        var text=id!=null && _automaticMusic.TryGetValue(id,out var entry)&&!RecordingLyricsHoldStore.Shared.IsHeld(id)?entry.Result.Text:null;
        Field("Título",!string.IsNullOrWhiteSpace(song?.TrackName)?song.TrackName:text?.FoundTrack);
        Field("Artista",!string.IsNullOrWhiteSpace(song?.Artist)?song.Artist:text?.FoundArtist);
        if(HasPreparedNext)Field("Identificação na fila",CurrentQueueHeadLabel());
        if(id!=null && YoutubeSearchView.CoreWebView2 is {} web && YouTubeLink.TryGetVideoId(web.Source)==id)
            Field("Título no YouTube",web.DocumentTitle);
        Field("Link",url);Field("Próxima música",NextTrackText.Text);Field("Letra",NextLyricsText.Text);
        dialog.ShowDialog();
    }
}
