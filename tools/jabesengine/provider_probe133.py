"""Metadata-only provider qualification; no inference, no logging secrets."""
import json,os,re,sys,urllib.request,urllib.error
class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self,*args,**kwargs): return None
opener=urllib.request.build_opener(NoRedirect())
def call(url,headers,body=None):
    req=urllib.request.Request(url,headers={"User-Agent":"JABESENGINE-V133","Accept":"application/json",**headers},data=None if body is None else json.dumps(body).encode())
    try:
        with opener.open(req,timeout=25) as r:
            raw=r.read(4*1024*1024+1)
            if len(raw)>4*1024*1024: raise ValueError("response too large")
            return r.status,json.loads(raw)
    except urllib.error.HTTPError as e:
        return e.code,{}
def main(provider):
    names={"gemini":"GEMINI_API_KEY","cohere":"COHERE_API_KEY","nvidia":"NVIDIA_API_KEY","cloudflare":"CLOUDFLARE_API_TOKEN"}
    token=os.environ.get(names[provider],"").strip()
    if not token: raise SystemExit("MISSING_SECRET "+names[provider])
    def query(key):
        h={"Authorization":"Bearer "+key}
        if provider=="gemini":
            return call("https://generativelanguage.googleapis.com/v1beta/models?pageSize=20",{"x-goog-api-key":key})
        if provider=="cohere":
            return call("https://api.cohere.com/v1/check-api-key",{**h,"Content-Type":"application/json"},{})
        if provider=="nvidia":
            return call("https://integrate.api.nvidia.com/v1/models",h)
        account=os.environ.get("CLOUDFLARE_ACCOUNT_ID","").strip()
        if not re.fullmatch("[0-9a-fA-F]{32}",account): raise SystemExit("MISSING_OR_INVALID_CLOUDFLARE_ACCOUNT_ID")
        return call("https://api.cloudflare.com/client/v4/accounts/"+account+"/ai/models/search?per_page=5",h)
    invalid,bad=query("invalid-jabesengine-v133-control")
    status,data=query(token)
    good={"gemini":lambda d:bool(d.get("models")),"cohere":lambda d:d.get("valid") is True,"nvidia":lambda d:bool(d.get("data")),"cloudflare":lambda d:d.get("success") is True and isinstance(d.get("result"),list)}[provider]
    verified=status==200 and good(data) and invalid in (400,401,403)
    if provider=="cohere":
        # The check-key endpoint may return HTTP 200 with valid=false.
        verified=status==200 and good(data) and (invalid in (400,401,403) or (invalid==200 and bad.get("valid") is False))
    if provider=="nvidia" and not verified:
        url="https://api.nvcf.nvidia.com/v2/nvcf/functions/ids"
        no,_=call(url,{"Authorization":"Bearer invalid-jabesengine-v133-control"})
        yes,_=call(url,{"Authorization":"Bearer "+token})
        verified=yes==200 and no in (400,401,403)
        print("V133_NVIDIA_SCOPED_METADATA",json.dumps({"http":yes,"invalid_control":no,"authenticated":verified,"inference":False}))
    if provider=="cloudflare":
        account=os.environ["CLOUDFLARE_ACCOUNT_ID"].strip()
        base="https://api.cloudflare.com/client/v4/"
        h={"Authorization":"Bearer "+token}
        def active(path):
            code,obj=call(base+path,h)
            return code,code==200 and obj.get("success") is True and obj.get("result",{}).get("status")=="active"
        user_code,user_ok=active("user/tokens/verify")
        account_code,account_ok=active("accounts/"+account+"/tokens/verify")
        print("V133_CLOUDFLARE_TOKEN",json.dumps({"user_http":user_code,"user_active":user_ok,"account_http":account_code,"account_active":account_ok,"workers_ai_metadata_http":status}))
    print("V133_PROVIDER_METADATA",json.dumps({"provider":provider,"http":status,"invalid_control":invalid,"authenticated":verified,"metadata_access":status==200 and good(data),"inference":False,"billing_verified":False}))
    if not verified: raise SystemExit("AUTH_NOT_VERIFIED")
if __name__=="__main__":
    main(sys.argv[1])
