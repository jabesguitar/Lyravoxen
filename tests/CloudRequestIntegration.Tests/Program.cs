using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Lyravoxen.Services;
if (args.Length==2 && args[0]=="generate")
{
    File.WriteAllText(args[1],CloudWorker.Build(new WhatsAppSettings{GroupName="Laboratório isolado"}));
    return;
}
if(args.Length!=2||args[0]!="test")throw new ArgumentException("mode");
var uri=new Uri(args[1]);
if(uri.Host!="127.0.0.1"||uri.Scheme!="http")throw new InvalidOperationException("Loopback only");
var isolated=Environment.GetEnvironmentVariable("XDG_DATA_HOME")??throw new InvalidOperationException("missing isolation");
if(Path.GetFullPath(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData))!=Path.GetFullPath(isolated))
    throw new InvalidOperationException("Data directory not isolated");
var token="v45-local-test-token";
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("V45_REQUEST_PASS "+label);}
using var http=new HttpClient{BaseAddress=uri,Timeout=TimeSpan.FromSeconds(10)};
var page=await http.GetStringAsync("/pedido");
Check(page.Contains("/enviar")&&page.Contains("<form")&&!page.Contains(token),"public-form-without-token");
Check((await http.GetAsync("/pedidos")).StatusCode==HttpStatusCode.Unauthorized,"private-queue-protected");
Check((await CloudRequestClient.PingAsync(uri.ToString(),token)).Ok,"actual-client-authenticated");
Check(!(await CloudRequestClient.PingAsync(uri.ToString(),"invalid")).Ok,"wrong-token-rejected");
var songs=new[]{("Nossa Canção","Yd1QaMhz6ac"),("Com Muito Louvor","DnTc_3RiVJw"),("Festa na Igrejinha","P2hngnAbpbI"),("Faz um Milagre em Mim","kHw2OYpimE4"),("Bênçãos Que Não Têm Fim","wdFYr8oaC8U"),("Plena Paz","YuWVBjJnY7k")};
var text="Conjunto: Laboratório\n"+string.Join("\n",songs.Select((s,i)=>$"{i+1}. {s.Item1} - https://www.youtube.com/watch?v={s.Item2}"));
using(var response=await http.PostAsJsonAsync("/enviar",new{text}))Check(response.IsSuccessStatusCode,"real-worker-six-link-message");
var fetched=await CloudRequestClient.FetchAsync(uri.ToString(),token,"");
Check(fetched.Ok&&fetched.Items.Count==1&&fetched.Version.Length>0,"actual-client-fetch");
var requests=new List<SongRequest>();
foreach(var item in fetched.Items)foreach(var json in SongRequestStore.MessagesToJson(item.Text))
{
    var parsed=SongRequestStore.Parse(json,requests,DateTime.UtcNow);
    Check(parsed.Ok,"actual-message-parser");
    requests.AddRange(parsed.Added);
}
Check(requests.Count==6&&requests.Select(s=>s.Url).Distinct().Count()==6,"six-distinct-requests");
Check(requests.Zip(songs).All(x=>x.First.Name==x.Second.Item1&&x.First.Url.EndsWith(x.Second.Item2)&&x.First.Group=="Laboratório"),"names-links-and-group-preserved");
SongRequestStore.Save(requests);
var loaded=SongRequestStore.Load();
Check(loaded.Count==6&&loaded.Select(s=>s.Id).SequenceEqual(requests.Select(s=>s.Id)),"actual-store-persistence");
var unchanged=await CloudRequestClient.FetchAsync(uri.ToString(),token,fetched.Version);
Check(unchanged.Ok&&unchanged.Items.Count==0,"unchanged-version-no-reimport");
var other=await CloudRequestClient.FetchAsync(uri.ToString(),token,"");
Check(other.Ok&&other.Items.Count==1,"second-client-receives-without-ack");
var replay=SongRequestStore.MessagesToJson(other.Items[0].Text).Select(j=>SongRequestStore.Parse(j,loaded,DateTime.UtcNow)).ToArray();
Check(replay.All(x=>!x.Ok&&x.Added.Count==0),"duplicate-message-rejected");
Check((await http.PostAsJsonAsync("/enviar",new{text="Sem link"})).StatusCode==HttpStatusCode.BadRequest,"invalid-message-rejected");
Console.WriteLine("V45_CLOUD_REQUEST_SUMMARY "+JsonSerializer.Serialize(new{checks,requests=loaded.Count,actualWorker=true,actualDesktopClient=true,actualDesktopParser=true,actualStore=true,localMockKv=true,productionTouched=false,acousticVerified=false}));
namespace Lyravoxen.Services{internal static class AppLog{public static void Error(string message,Exception ex)=>throw new InvalidOperationException(message,ex);}}
