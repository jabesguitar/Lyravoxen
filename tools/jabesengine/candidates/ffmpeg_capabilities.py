"""Local FFmpeg capability inspection. No model downloads or execution of external skills."""
import re,subprocess,pathlib,json
def inspect(executable):
    p=pathlib.Path(executable).resolve(strict=True)
    def invoke(*args):
        return subprocess.run([str(p),"-hide_banner",*args],capture_output=True,check=True,timeout=15,text=True).stdout
    version=invoke("-version").splitlines()[0]
    filters=invoke("-filters")
    names=set(re.findall(r"^\s*[TSC.]{3}\s+(\w+)\s+",filters,re.M))
    return dict(version=version,whisper="whisper" in names,subtitles="subtitles" in names,highpass="highpass" in names,lowpass="lowpass" in names,local=True,paidFallback=False)
if __name__=="__main__":
    import sys
    print(json.dumps(inspect(sys.argv[1])))
