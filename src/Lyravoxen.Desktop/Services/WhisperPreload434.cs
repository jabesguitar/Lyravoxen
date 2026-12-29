using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
namespace Lyravoxen.Services;

// Run only on the existing NoAVX decision, before the first factory. No PATH mutation.
internal static class WhisperPreload434
{
    private static readonly (string file,string digest)[] Dependencies={
        ("ggml-base-whisper.dll","ED8812BC015BEE6832F084E9E5BC28A392820FC7458B48EFA1953DF86880264B"),
        ("ggml-cpu-whisper.dll","89EDD45C99CA8D1C6697F19839DDCB3C184270E32AFB54CDF7AA5322DB909BE0"),
        ("ggml-whisper.dll","45FC2EB92BCF39E80C4721660B03BC1B90A3C429DB00FDF18534CB6D8ACC3791"),
        ("whisper.dll","314453E2C9FAFECD65F2E8A364054DE93C36EAC2A133D04437C5BBEEE52C7DA3")
    };
    [DllImport("kernel32.dll",EntryPoint="LoadLibraryExW",ExactSpelling=true,CharSet=CharSet.Unicode,SetLastError=true)]
    private static extern IntPtr Load(string path,IntPtr unused,uint flags);
    private static bool loaded;
    internal static string Prepare(string app)
    {
        lock(Dependencies){
            if(loaded)return "already_ready";
            var dir=Path.Combine(app,"runtimes","noavx","win-x64");
            var locks=new List<FileStream>();
            var handles=new Stack<IntPtr>();
            try{
                foreach(var (file,digest) in Dependencies){
                    var stream=File.OpenRead(Path.Combine(dir,file));
                    locks.Add(stream);
                    if(Convert.ToHexString(SHA256.HashData(stream))!=digest)return "other_build "+file;
                }
                foreach(var (file,_) in Dependencies){
                    // LOAD_LIBRARY_SEARCH_SYSTEM32 only. App-local fallbacks stay with Whisper.net.
                    var handle=Load(Path.Combine(dir,file),IntPtr.Zero,0x800);
                    if(handle==IntPtr.Zero)return file+" Win32="+Marshal.GetLastWin32Error();
                    handles.Push(handle);
                }
                loaded=true; // Keep the four references for this process, as for the native factory.
                return "ready";
            }catch(Exception ex){return "unavailable "+ex.GetType().Name;}
            finally{
                if(!loaded)while(handles.Count>0)NativeLibrary.Free(handles.Pop());
                foreach(var stream in locks)stream.Dispose();
            }
        }
    }
}
