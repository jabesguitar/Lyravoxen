"""Apply only to a disposable checkout of the pinned app."""
from pathlib import Path
import sys,shutil
root=Path(sys.argv[1])/'src/Lyravoxen.Desktop'
path=root/'MainWindow.xaml.cs'
s=path.read_text(encoding='utf-8-sig')
def swap(a,b):
    global s
    if s.count(a)!=1: raise ValueError(a)
    s=s.replace(a,b)
swap('    public MainWindow()', '    private LiveTap? diagnosticTap;\n    public MainWindow()')
swap('        InitializeComponent();','''        InitializeComponent();
        diagnosticTap = LiveTap.Open();
        Closed += (_,_) => diagnosticTap?.Dispose();''')
swap('            _playerSessionId = Guid.NewGuid()', '            diagnosticTap?.Stop();\n            _playerSessionId = Guid.NewGuid()')
swap('            if (root.TryGetProperty("type", out var type) && type.GetString() == "playerError")','''            if (diagnosticTap != null) {
                try {
                    var kind219 = root.GetProperty("type").GetString();
                    if (kind219 is "time" or "state") {
                        var id219 = YouTubeLink.TryGetVideoId(root.GetProperty("videoUrl").GetString());
                        var wanted219 = YouTubeLink.TryGetVideoId(_currentVideo?.Url) ?? _currentVideo?.VideoId;
                        var st219 = root.GetProperty("state").GetInt32();
                        if (_pendingOnlineResume || _isLocalAudioPlaying || st219 != 1 ||
                            string.IsNullOrEmpty(id219) || id219 != wanted219 ||
                            e.Source != "https://lyravoxen.local/index.html") diagnosticTap.Stop();
                        else if (kind219 == "time")
                            diagnosticTap.Observe(id219,_playerSessionId,root.GetProperty("seconds").GetDouble(),st219,
                                YoutubePlayer.CoreWebView2.IsDocumentPlayingAudio && !YoutubePlayer.CoreWebView2.IsMuted);
                    } else if (kind219 is "ready" or "playerError") diagnosticTap.Stop();
                } catch { diagnosticTap.Stop(); }
            }
            if (root.TryGetProperty("type", out var type) && type.GetString() == "playerError")''')
shutil.copyfile(Path(__file__).with_name('LiveTap.cs'),root/'LiveTap.cs')
path.write_text(s,encoding='utf-8-sig')
