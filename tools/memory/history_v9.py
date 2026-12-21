"""Incremental history index; metadata is not evidence of a successful test.
No remote downloads, private export, or automatic promotion. Derived index is rebuildable.
"""
import argparse, json, pathlib, zipfile
from brain_v9 import Brain, canonical, digest, require, tokens

def catalog(path):
    p=pathlib.Path(path)
    if p.suffix.lower()=='.zip':
        with zipfile.ZipFile(p) as z:
            info=z.getinfo('actions-catalog.json')
            require(info.file_size<=100_000_000,'catalog too large')
            s=json.loads(z.read(info))
    else:s=json.loads(p.read_text(encoding='utf-8-sig'))
    require(s.get('schema')=='actions-catalog-v1' and s.get('repo')=='jabesguitar/Lyravoxen','catalog scope')
    runs=s['runs'];require(len({r['id'] for r in runs})==len(runs)==s['unique_runs'],'catalog duplicate/count')
    return s

def sources(c, inventories):
    for r in c['runs']:
        yield dict(source='github_run_metadata',object_id=str(r['id']),version=digest(r),payload=r,scope='metadata_only')
    for inv in inventories:
        for folder in inv['folders']:
            for r in folder.get('entries',[]):
                payload=dict(r,folder_id=folder['id'],folder_name=folder['name'])
                yield dict(source='box_item_metadata',object_id=str(r['id']),version=digest(payload),payload=payload,scope='metadata_only')

class History:
    def __init__(self,brain):
        self.brain=brain;self.db=brain.db
        self.db.executescript("""
        create table if not exists history_index(id text primary key, body text not null);
        create virtual table if not exists history_fts using fts5(id unindexed,body,tokenize='unicode61 remove_diacritics 2');
        """)
    def ingest(self,items):
        added=0
        with self.db:
            self.db.execute('begin immediate')
            for e in items:
                require(e['scope']=='metadata_only','history source scope')
                key='history:'+digest([e['source'],e['object_id'],e['version']])
                obj=dict(id=key,kind='untrusted_source_metadata',envelope=e)
                added+=self.brain.append(obj)
                body=canonical(e)
                cur=self.db.execute('insert or ignore into history_index values(?,?)',(key,body))
                if cur.rowcount:self.db.execute('insert into history_fts values(?,?)',(key,body))
        return added
    def rebuild(self):
        with self.db:
            self.db.execute('begin immediate')
            self.db.execute('delete from history_fts');self.db.execute('delete from history_index')
            for key,body in self.db.execute('select id,body from events where id like ?',('history:%',)):
                obj=json.loads(body);e=obj['envelope'];require(obj['kind']=='untrusted_source_metadata' and e['scope']=='metadata_only','wrong historical scope')
                body=canonical(e);self.db.execute('insert into history_index values(?,?)',(key,body));self.db.execute('insert into history_fts values(?,?)',(key,body))
    def search(self,query,limit=12):
        q=' OR '.join('"'+t+'"' for t in list(dict.fromkeys(tokens(query)))[:24] if len(t)>1)
        if not q:return []
        return [json.loads(row[0]) for row in self.db.execute('select h.body from history_fts f join history_index h on h.id=f.id where history_fts match ? order by bm25(history_fts),h.id limit ?',(q,min(100,max(1,limit))))]
    def coverage(self):
        counts={}
        for (body,) in self.db.execute('select body from history_index'):
            e=json.loads(body);counts.setdefault(e['source'],set()).add(e['object_id'])
        return dict(unique_objects={k:len(v) for k,v in counts.items()},metadata_versions=self.db.execute('select count(*) from history_index').fetchone()[0],logs_content_verified=False,artifact_contents_verified=False,execution_permit=False)

def main():
    p=argparse.ArgumentParser();p.add_argument('--db',required=True);p.add_argument('--catalog');p.add_argument('--box',action='append',default=[]);p.add_argument('--query');p.add_argument('--rebuild',action='store_true');a=p.parse_args()
    b=Brain(a.db);h=History(b);added=0
    if a.catalog:added=h.ingest(sources(catalog(a.catalog),[json.loads(pathlib.Path(x).read_text(encoding='utf-8-sig')) for x in a.box]))
    if a.rebuild:h.rebuild()
    print(json.dumps(dict(h.coverage(),added=added,tip=b.tip(),matches=h.search(a.query) if a.query else []),ensure_ascii=False,indent=2));b.db.close()
if __name__=='__main__':main()
