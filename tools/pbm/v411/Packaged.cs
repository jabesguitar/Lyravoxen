using System;
using System.IO;
using System.Reflection;
using System.Windows.Controls;
using System.Threading;
using System.Threading.Tasks;

namespace Lyravoxen;

// Bind the historical standby probe to the distributed assembly, not a copy of the source.
internal sealed class Standby402 {
    internal static readonly Assembly App=Assembly.LoadFrom(Path.GetFullPath("app/Lyravoxen.dll"));
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    readonly Type type=App.GetType("Lyravoxen.Standby402",true)!;
    readonly object instance;
    public Standby402(MediaElement p,string key,string path) {
        instance=Activator.CreateInstance(type,Flags,null,new object[]{p,key,path},null)!;
    }
    object? Call(string method,params object[] args)=>type.GetMethod(method,Flags)!.Invoke(instance,args);
    public Task<bool> Prepare(double duration,CancellationToken stop)=>(Task<bool>)Call("Prepare",duration,stop)!;
    public bool Take(string key,string path)=>(bool)Call("Take",key,path)!;
    public void Cancel()=>Call("Cancel");
}
internal static class Handoff390 {
    public static Task<double?> Seek(MediaElement p,double t,Func<bool> current)=>
        (Task<double?>)Standby402.App.GetType("Lyravoxen.Handoff390",true)!
        .GetMethod("Seek",BindingFlags.NonPublic|BindingFlags.Static)!
        .Invoke(null,new object?[]{p,t,current,null})!;
}
