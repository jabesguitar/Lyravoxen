"""Shared backoff for optional sung-reference search. No real API calls in tests."""
from pathlib import Path
import sys,subprocess,tempfile
src=Path(sys.argv[1] if len(sys.argv)>1 else 'src/Lyravoxen.Desktop')
path=src/'Services/YouTubeDataApiSearchService.cs'
s=path.read_text(encoding='utf-8-sig')
def swap(a,b):
    global s
    if s.count(a)!=1: raise ValueError(a)
    s=s.replace(a,b)
anchor='    public async Task<IReadOnlyList<YouTubeVideoSearchCandidate>> SearchSungReferencesAsync('
swap(anchor,'''    // Searches share one process-wide gate, even across short-lived service instances.
    private static readonly SemaphoreSlim SearchGate389 = new(1,1);
    private static DateTimeOffset Resume389 = DateTimeOffset.MinValue;
'''+anchor)
anchor='        await ConsumeQuotaAsync(cancellationToken);'
swap(anchor,'''        await SearchGate389.WaitAsync(cancellationToken);
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            if(DateTimeOffset.UtcNow < Resume389)
                return Array.Empty<YouTubeVideoSearchCandidate>();
            return await SearchCore389(track,artist,apiKey,cancellationToken);
        }
        finally { SearchGate389.Release(); }
    }

    private async Task<IReadOnlyList<YouTubeVideoSearchCandidate>> SearchCore389(
        string track, string? artist, string apiKey, CancellationToken cancellationToken)
    {
'''+anchor)
anchor='''        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException("A pesquisa oficial do YouTube falhou (HTTP " +'''
swap(anchor,'''        if ((int)response.StatusCode == 429)
        {
            var now = DateTimeOffset.UtcNow;
            var retry = response.Headers.RetryAfter;
            var wait = retry?.Delta ?? ((retry?.Date ?? now.AddMinutes(5)) - now);
            if(wait < TimeSpan.FromSeconds(60)) wait=TimeSpan.FromSeconds(60);
            Resume389 = wait >= DateTimeOffset.MaxValue-now ? DateTimeOffset.MaxValue : now+wait;
            // Empty result intentionally resumes FindSungReferenceAsync at its catalogue path.
            return Array.Empty<YouTubeVideoSearchCandidate>();
        }
'''+anchor)
path.write_text(s,encoding='utf-8')
if '--test' in sys.argv:
    with tempfile.TemporaryDirectory() as d:
        root=Path(d)
        (root/'test.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup></Project>')
        (root/path.name).write_text(s,encoding='utf-8')
        (root/'Program.cs').write_text('''using Lyravoxen.Services;
using System.Net;
using System.Text.Json;
var fake=new Fake();
using var http=new HttpClient(fake);
var path=Path.GetFullPath("quota.json");
var tasks=Enumerable.Range(0,6).Select(i=>new YouTubeDataApiSearchService(path,http).SearchSungReferencesAsync(
    "Chuva de Verão","Cícero Nogueira","synthetic-key",CancellationToken.None));
var sets=await Task.WhenAll(tasks);
using var json=JsonDocument.Parse(File.ReadAllText(path));
if(sets.Any(x=>x.Count!=0)||fake.Count!=1||json.RootElement.GetProperty("Used").GetInt32()!=1)
    throw new Exception("429 did not suppress repeated network and quota calls");
try{
    await new YouTubeDataApiSearchService(path,http).SearchSungReferencesAsync("Teste",null,"synthetic-key",new CancellationToken(true));
    throw new Exception("cancellation lost");
}catch(OperationCanceledException){}
Console.WriteLine("V389 synthetic 429: 6 searches, 1 request, 1 quota use, cancellation respected");
sealed class Fake:HttpMessageHandler {
    public int Count;
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct){
        Interlocked.Increment(ref Count);await Task.Delay(15,ct);
        var r=new HttpResponseMessage(HttpStatusCode.TooManyRequests);
        r.Headers.RetryAfter=new System.Net.Http.Headers.RetryConditionHeaderValue(TimeSpan.FromMinutes(8));
        return r;
    }
}''',encoding='utf-8')
        subprocess.run(['dotnet','run','--configuration','Release'],cwd=d,check=True)
