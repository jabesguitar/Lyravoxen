"""Free-only infrastructure selection. No provisioning, billing or remote writes."""
def plan(kind, *, public=False, commercial=False, account_verified=False, free_quota_verified=False, persistent=False):
    choices={
      "static": ["cloudflare-pages", "github-pages"],
      "api": ["cloudflare-workers", "oracle-always-free"],
      "server": ["oracle-always-free"],
      "agent": ["oracle-always-free"],
      "test": ["local", "github-actions"]
    }
    if kind not in choices: raise ValueError("unknown workload")
    candidates=choices[kind][:]
    if commercial or not public:
        candidates=[x for x in candidates if x!="github-pages"]
    if persistent:
        candidates=[x for x in candidates if x=="oracle-always-free"]
    return {"candidates":candidates,"provision":False,
      "remote_ready":bool(account_verified and free_quota_verified and candidates),
      "requires_current_limits_check":True,"paid_fallback":False,
      "public_deploy_requires_explicit_request":True}
def browser_plan(task, *, obscura_qualified=False, needs_media=False, needs_full_browser=False):
    if task not in ("http","dom","interaction","screenshot"): raise ValueError("unknown browser task")
    if needs_media or needs_full_browser:
        engine="existing-full-browser"
    elif task=="http":
        engine="http-client"
    elif obscura_qualified:
        engine="obscura-standard"
    else:
        engine="existing-full-browser"
    return {"engine":engine,"paid_fallback":False,"replace_product_player":False,
            "requires_authorized_target":True,"persistent_session":False}

if __name__=="__main__":
    assert plan("static",public=True)["candidates"]==["cloudflare-pages","github-pages"]
    assert plan("static",public=True,commercial=True)["candidates"]==["cloudflare-pages"]
    assert plan("static")["candidates"]==["cloudflare-pages"]
    assert plan("api")["candidates"]==["cloudflare-workers","oracle-always-free"]
    assert plan("agent",persistent=True)["candidates"]==["oracle-always-free"]
    assert not plan("test",persistent=True)["candidates"]
    assert not plan("server",account_verified=True)["remote_ready"]
    assert not plan("server",free_quota_verified=True)["remote_ready"]
    assert plan("server",account_verified=True,free_quota_verified=True)["remote_ready"]
    assert not plan("server",account_verified=True,free_quota_verified=True)["provision"]
    for k in ("static","api","server","agent","test"):
        assert not plan(k)["paid_fallback"] and not plan(k)["provision"]
    assert browser_plan("http")["engine"]=="http-client"
    assert browser_plan("dom")["engine"]=="existing-full-browser"
    for task in ("dom","interaction","screenshot"):
        assert browser_plan(task,obscura_qualified=True)["engine"]=="obscura-standard"
    assert browser_plan("dom",obscura_qualified=True,needs_media=True)["engine"]=="existing-full-browser"
    assert browser_plan("dom",obscura_qualified=True,needs_full_browser=True)["engine"]=="existing-full-browser"
    assert not browser_plan("dom",obscura_qualified=True)["replace_product_player"]
    print("JABESENGINE_FREE_INFRA 23/23 PASS")
