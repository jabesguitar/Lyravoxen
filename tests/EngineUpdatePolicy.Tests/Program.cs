using Lyravoxen.Services;
var x=new AiEngineUpdate("test","Test","owner/repo","local","2.0","notes","https://github.com/owner/repo/releases/tag/2.0",null,true,"runtime.zip","https://github.com/owner/repo/releases/download/2.0/runtime.zip",new string('a',64),"review","candidate",InstalledVersion:"1.0");
int n=0;
void Check(bool ok){if(!ok)throw new Exception("update policy check "+(n+1));n++;}
bool E(AiEngineUpdate a,string? d="accepted",bool observed=true)=>EngineUpdateStagingPolicy.Eligible(a,d,observed);
Check(E(x));Check(!E(x,null));Check(!E(x,"deferred"));Check(!E(x,"staged"));Check(!E(x,observed:false));Check(!E(x with{IsRelease=false}));Check(!E(x with{Sha256=null}));Check(!E(x with{Sha256="bad"}));Check(!E(x with{AssetUrl="https://example.com/runtime.zip"}));Check(!E(x with{AssetUrl="https://github.com/other/repo/releases/download/2.0/runtime.zip"}));Check(!E(x with{AssetName="../runtime.zip"}));Check(!E(x with{InstalledVersion="2.0"}));Check(!E(x with{InstalledVersion="3.0"}));Check(!E(x with{AssetUrl="http://github.com/owner/repo/releases/download/2.0/runtime.zip"}));Check(!E(x with{AssetUrl="https://user@github.com/owner/repo/releases/download/2.0/runtime.zip"}));Check(!E(x with{AssetUrl="https://github.com:444/owner/repo/releases/download/2.0/runtime.zip"}));
var ids=AiEngineUpdateCatalogService.Sources.Concat(AiEngineUpdateCatalogService.ModelSources).Select(s=>s.Id).ToArray();
Check(ids.Distinct().Count()==ids.Length);Check(new[]{"ffmpeg","whisper-cpp","synctoolbox","librosa","tesseract","onnxruntime","basic-pitch","ctc-segmentation","music-lyrics-ctc-model"}.All(ids.Contains));
Console.WriteLine($"V50_UPDATE_POLICY {n}/{n} PASS sources={ids.Length}; preparation only");
