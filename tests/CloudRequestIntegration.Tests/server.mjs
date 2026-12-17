import http from 'node:http';
import fs from 'node:fs';
import {pathToFileURL} from 'node:url';
const worker=(await import(pathToFileURL(process.argv[2]).href)).default;
class KV {
 constructor(){this.m=new Map()}
 async get(k){return this.m.get(k)??null}
 async put(k,v){this.m.set(k,v)}
 async delete(k){this.m.delete(k)}
 async list(o={}){let all=[...this.m.keys()].filter(k=>k.startsWith(o.prefix||'')).sort();let start=o.cursor?Math.max(0,all.indexOf(o.cursor)+1):0;let page=all.slice(start,start+(o.limit||1000));let complete=start+page.length>=all.length;return {keys:page.map(name=>({name})),cursor:complete?'':page.at(-1),list_complete:complete}}
}
const env={PEDIDOS:new KV(),ADMIN_TOKEN:'v45-local-test-token'};
const server=http.createServer(async(req,res)=>{
 try{
  const chunks=[];let size=0;
  for await(const c of req){size+=c.length;if(size>20000)throw Error('size');chunks.push(c)}
  const headers=new Headers();for(const [k,v] of Object.entries(req.headers))if(v!==undefined)headers.set(k,Array.isArray(v)?v.join(','):v);
  const body=Buffer.concat(chunks);
  const input=new Request('http://127.0.0.1'+req.url,{method:req.method,headers,...(body.length?{body}:{} )});
  const r=await worker.fetch(input,env);res.writeHead(r.status,Object.fromEntries(r.headers));res.end(Buffer.from(await r.arrayBuffer()));
 }catch(e){res.writeHead(500);res.end('local adapter error')}
});
server.listen(0,'127.0.0.1',()=>fs.writeFileSync(process.argv[3],String(server.address().port)));
