using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Collections.Generic;
using System.Linq;

namespace Lyravoxen;

// Called on the existing background reader. One Portuguese recognizer per app.
// Native libraries are loaded by absolute path and kept alive with the engine.
internal sealed class Native438
{
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    private static extern IntPtr LoadLibraryExW(string path,IntPtr reserved,uint flags);
    private static IntPtr Load(string path){
        var lib=LoadLibraryExW(Path.GetFullPath(path),IntPtr.Zero,0x1100);
        return lib!=IntPtr.Zero?lib:throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
    }
    private static T Fn<T>(IntPtr lib,string name) where T:Delegate =>
        Marshal.GetDelegateForFunctionPointer<T>(NativeLibrary.GetExport(lib,name));
    private delegate IntPtr Create();
    private delegate int Init(IntPtr h,[MarshalAs(UnmanagedType.LPUTF8Str)] string path,[MarshalAs(UnmanagedType.LPUTF8Str)] string lang);
    private delegate void Mode(IntPtr h,int mode);
    private delegate IntPtr Read([In] byte[] data,UIntPtr size);
    private delegate void Destroy(ref IntPtr h);
    private delegate void Set(IntPtr h,IntPtr pix);
    private delegate IntPtr Tsv(IntPtr h,int page);
    private delegate void Release(IntPtr h);
    private readonly IntPtr engine;
    private readonly Read read;
    private readonly Destroy destroy;
    private readonly Set set;
    private readonly Tsv tsv;
    private readonly Release free,clear;
    private static readonly object Gate=new();
    private static Native438? instance;
    private Native438(string folder){
        var lept=Load(Path.Combine(folder,"libleptonica-6.dll"));
        var tess=Load(Path.Combine(folder,"libtesseract-5.dll"));
        read=Fn<Read>(lept,"pixReadMem");
        destroy=Fn<Destroy>(lept,"pixDestroy");
        set=Fn<Set>(tess,"TessBaseAPISetImage2");
        tsv=Fn<Tsv>(tess,"TessBaseAPIGetTsvText");
        free=Fn<Release>(tess,"TessDeleteText");
        clear=Fn<Release>(tess,"TessBaseAPIClear");
        engine=Fn<Create>(tess,"TessBaseAPICreate")();
        if(engine==IntPtr.Zero)throw new IOException("OCR init");
        try{
            if(Fn<Init>(tess,"TessBaseAPIInit3")(engine,Path.Combine(folder,"tessdata"),"por")!=0)throw new IOException("OCR language");
            Fn<Mode>(tess,"TessBaseAPISetPageSegMode")(engine,6);
            var dispose=Fn<Release>(tess,"TessBaseAPIDelete");
            AppDomain.CurrentDomain.ProcessExit+=(_,_)=>{
                if(Monitor.TryEnter(Gate,500)){
                    try{dispose(engine);}finally{Monitor.Exit(Gate);}
                }
            };
        }catch{Fn<Release>(tess,"TessBaseAPIDelete")(engine);throw;}
    }
    internal static string Recognize(string folder,byte[] png,CancellationToken token){
        lock(Gate){
            token.ThrowIfCancellationRequested();
            var api=instance??=new Native438(folder);
            token.ThrowIfCancellationRequested();
            var pix=api.read(png,(UIntPtr)png.Length);
            if(pix==IntPtr.Zero)throw new InvalidDataException("OCR image");
            try{
                api.set(api.engine,pix);
                var result=api.tsv(api.engine,0);
                if(result==IntPtr.Zero)throw new IOException("OCR result");
                try{
                    token.ThrowIfCancellationRequested();
                    return "header\n"+Marshal.PtrToStringUTF8(result);
                }finally{api.free(result);}
            }finally{api.clear(api.engine);api.destroy(ref pix);}
        }
    }
}
