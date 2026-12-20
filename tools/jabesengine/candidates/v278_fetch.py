"""Opt-in fetch of named public research inputs. Does not install or publish."""
from pathlib import Path
import argparse,subprocess,hashlib,json,tempfile
def get(dest,url,sha):
    p=Path(dest)
    p.parent.mkdir(exist_ok=True,parents=True)
    def ok(f):
        with f.open('rb') as stream:return hashlib.file_digest(stream,'sha256').hexdigest()==sha
    if p.exists():
        if not ok(p):raise ValueError(str(p))
        return
    with tempfile.TemporaryDirectory(dir=p.parent) as d:
        t=Path(d)/'download'
        subprocess.run(['curl','-fsSL','--proto','=https','--proto-redir','=https','--retry','1','--max-time','600','--max-filesize','650000000','-o',str(t),url],check=True)
        if not ok(t):raise ValueError(str(p))
        t.replace(p)
if __name__=='__main__':
    p=argparse.ArgumentParser()
    p.add_argument('group',choices=['mec','base','small','pt','en','jamendo'])
    group=p.parse_args().group
    files=json.loads(Path(__file__).with_name('v278_downloads.json').read_text())
    for item in files[group]:get(*item)
