using System.Text;
using Text_Grab.Models;
using Text_Grab.Services;
if (args.Length != 1 || (args[0] != "pt-BR" && args[0] != "en-US")) return 2;
const int limit = 20*1024*1024;
using var image = new MemoryStream();
using var input = Console.OpenStandardInput();
var buffer = new byte[65536];
int n;
while ((n = await input.ReadAsync(buffer)) != 0) {
    if (image.Length+n>limit) return 2;
    image.Write(buffer,0,n);
}
if (image.Length<8) return 2;
image.Position=0;
try {
    var options=new OcrOptions(false,false,false,false,false,args[0]);
    using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(30));
    var text=await new OcrService().OcrImageAsync(image,options,timeout.Token);
    Console.OutputEncoding=new UTF8Encoding(false);
    Console.Write(text);
    return 0;
} catch (Exception e) {
    Console.Error.WriteLine(e.GetType().Name);
    return 1;
}