import { createRequire } from 'module';
const require = createRequire((process.env.PW_MODULES||'/opt/npm-tools/node_modules/'));
const { chromium } = require('playwright');
import http from 'http';
import fs from 'fs';
let pass=0, fail=0; const ok=(c,m)=>{ if(c){pass++;} else {fail++; console.log('FALHOU:',m);} };
const page_html=fs.readFileSync('./phone_page.html','utf8');
const remoteLiveSource=fs.readFileSync('../../src/Lyravoxen.Desktop/MainWindow.RemoteLive.cs','utf8');
const remoteCommandSource=fs.readFileSync('../../src/Lyravoxen.Desktop/MainWindow.Remote.cs','utf8');
const remoteRequestsSource=fs.readFileSync('../../src/Lyravoxen.Desktop/MainWindow.Requests.cs','utf8');
const bibleWindowSource=fs.readFileSync('../../src/Lyravoxen.Desktop/MainWindow.xaml.cs','utf8');
ok(remoteLiveSource.includes('synchronized = CurrentVideoHasSavedSynchronization() && !_playbackEnded'), 'estado remoto libera o Cadastro quando EndPlayback marca a faixa como encerrada, sem remover a sincronização salva');

// ---- computador falso: mesma estrutura JSON do BuildLiveJson (C#)
const S={pin:'1234',now:null,next:null,manual:false,chapter:3,biblePreview:{reference:'João 3:16',text:'Porque Deus amou o mundo de tal maneira',source:'Almeida Revista e Corrigida · prévia local',state:'PRONTO PARA PROJETAR'},bibleNavigation:{book:'João',bookNumber:43,chapter:3,chapterCount:21,verse:16,verseCount:36},bibleBooks:[{number:1,name:'Gênesis',chapters:50},{number:19,name:'Salmos',chapters:150},{number:43,name:'João',chapters:21},{number:66,name:'Apocalipse',chapters:22}],lib:[{id:'LIB00000001',title:'Santo — Fernandinho',lyrics:'sync'},{id:'LIB00000002',title:'Reconstrução — Eliã Oliveira',lyrics:'none'}],
 requests:[{id:'r1',name:'Grande é o Senhor',group:'Jovens',videoId:'REQ00000001',lyrics:'✅ Letra sincronizada no catálogo: Grande é o Senhor — Adhemar.'},
           {id:'r2',name:'<img src=x onerror="window.__xss=1">',group:'<b>x</b>',videoId:'REQ00000002',lyrics:'❌ Letra não encontrada no catálogo. Será preciso cadastrar.'}],
 log:[],checkingUntil:0,lyricsState:{track:'Canção de teste',title:'Canção de teste',composer:'Autor teste',artist:'Grupo teste',playing:true,mode:'manual',selected:0,canMark:true,hasSourceText:true,synchronized:false,preview:'Verso de teste',unsaved:true,items:[{index:0,section:'Verso 1 · ocorrência 1',text:'Verso de teste',time:'00:10',status:'Marcado',selected:true},{index:1,section:'Coro · ocorrência 1',text:'Coro de teste',time:'--:--',status:'Pendente',selected:false}]},tap:{active:false,marked:0,total:0,nextLine:''},recent:[{id:'REC00000001',title:'Aleluia <b>x</b> — Coral',lyrics:'sync'}],hasText:false,hasCues:true,namesRev:0,queue:[],autoAdvance:false,canFetchText:false};
const live=()=>({biblePreview:S.biblePreview,bibleBooks:S.bibleBooks,bibleNavigation:{book:S.bibleNavigation.book,bookNumber:S.bibleNavigation.bookNumber,chapter:S.chapter||S.bibleNavigation.chapter,chapterCount:S.bibleNavigation.chapterCount,verse:S.bibleNavigation.verse,verseCount:S.bibleNavigation.verseCount},queue:S.queue.map((q,i)=>({i,id:q.id,title:q.title,lyrics:'🔎 Verificando se tem letra…'})),autoAdvance:S.autoAdvance,canFetchText:S.canFetchText,now:{title:S.now?S.now.title:'',state:S.now?S.now.state:'parada',line:S.now?S.now.line:'',next:S.now?S.now.nextLine:'',manual:!!(S.now&&S.manual),cues:S.now?12:0,hasCues:S.hasCues,hasText:S.hasText},tap:S.tap,recent:S.recent,
 next:S.next?{videoId:S.next.videoId,title:S.next.title,status:Date.now()<S.checkingUntil?'checking':S.next.status,headline:Date.now()<S.checkingUntil?'🔎 Verificando se tem letra…':S.next.headline,preview:Date.now()<S.checkingUntil?[]:S.next.preview,track:S.next.track,artist:S.next.artist,autoSync:!!S.next.autoSync,canConfirm:Date.now()>=S.checkingUntil&&S.next.status==='synced'&&!S.next.rejected&&!S.next.autoSync,rejected:!!S.next.rejected,namesRev:S.namesRev,warning:S.next.warning}:null,
 requestCount:S.requests.length,requests:S.requests.map(r=>({id:r.id,name:r.name,group:r.group,lyrics:r.lyrics,offline:!!r.offline,offlinePending:!!r.offlinePending,offlineStatus:r.offlineStatus||""}))});
const mkNext=(videoId,title,status)=>({videoId,title,status,autoSync:false,headline:status==='synced'?'✅ Letra sincronizada no catálogo: Grande é o Senhor — Adhemar.':status==='library'?'✅ Letra já cadastrada na sua biblioteca (12 frases sincronizadas).':'❌ Letra não encontrada no catálogo. Será preciso cadastrar.',
  preview:status==='notfound'?[]:['Grande é o Senhor','E digno de louvor','Na cidade do nosso Deus','Seu santo monte'],track:status==='notfound'?'':'Grande é o Senhor',artist:status==='notfound'?'':'Adhemar',warning:status==='notfound'?'sem letra cadastrada: não vai projetar':''});
function handle(c,a){
  S.log.push([c,a]);
  switch(c){
   case 'reqdownload':{const p=JSON.parse(a);S.requestOffline=p;return 'Cópia offline validada e associada ao pedido. Validade até 16/12/2026.';}
   case 'reqlyricsstate':return JSON.stringify({ok:true,requestId:a,track:'Grande é o Senhor',artist:'Adhemar',manualText:'',status:'Pronto para buscar ou colar.',candidates:[]});
   case 'reqlyricssearch':{const p=JSON.parse(a);S.requestLyricsSearch=p;return JSON.stringify({ok:true,requestId:p.requestId,track:p.track,artist:p.artist,manualText:'',status:'2 versões encontradas.',candidates:[{index:0,track:'Grande é o Senhor',artist:'Adhemar',preview:'Grande é o Senhor\nE digno de louvor',availability:'Synced',cueCount:12,artistMatches:true},{index:1,track:'Grande é o Senhor (ao vivo)',artist:'Adhemar',preview:'Grande é o Senhor',availability:'PlainOnly',cueCount:0,artistMatches:true}]});}
   case 'reqlyricspaste':{const p=JSON.parse(a);S.requestLyricsPaste=p;const request=S.requests.find(x=>x.id===p.requestId);if(!request)return 'Esse pedido não está mais na lista.';if(!S.next)S.next=mkNext(request.videoId,p.track||request.name,'notfound');return '🟡 Texto salvo sem tempos. Próxima música preparada para conferência manual; a música atual não foi interrompida.';}
   case 'reqlyricsuse':{const p=JSON.parse(a);S.requestLyricsUse=p;const request=S.requests.find(x=>x.id===p.requestId);if(!request)return 'Esse pedido não está mais na lista.';if(!S.next)S.next=mkNext(request.videoId,request.name,'notfound');return '✅ Letra escolhida. Próxima música preparada para conferência manual.';}
   case 'lyricsstate':return JSON.stringify(S.lyricsState);
   case 'lyricsbuild':S.lyricsBuildRequested=true;return '2 cartões atualizados no computador.';
   case 'lyricssearch':S.lyricsSearchArgument=a;return JSON.stringify({query:'Canção de teste Grupo teste',message:'2 versões encontradas.',results:[{index:0,title:'Canção de teste',artist:'Grupo teste',album:'Ao Vivo',duration:'03:20',timedCount:12,hasTimed:true,preview:'Primeira linha\\nSegunda linha'},{index:1,title:'Canção de teste (estúdio)',artist:'Grupo teste',album:'Estúdio',duration:'03:18',timedCount:0,hasTimed:false,preview:'Letra sem tempos'}]});
   case 'lyricsuse':S.lyricsUseArgument=a;S.lyricsState.unsaved=true;return '✅ Letra importada para o rascunho.';
   case 'lyricspaste':
    if(a.trim().length<20)return 'O texto é muito curto.';
    S.lastLyricsPaste=a;S.lyricsState.unsaved=true;S.lyricsState.hasSourceText=true;
    return '✅ Letra recebida do Controle. 4 cartões gerados no rascunho.';
   case 'lyricsproject':S.lyricsState.selected=parseInt(a)||0;S.lyricsState.preview=S.lyricsState.items[S.lyricsState.selected]?.text||'';S.log.push(['lyricsproject',a]);return 'Bloco projetado.';
   case 'lyricsclear':S.lyricsClearRequested=true;S.log.push(['lyricsclear','']);return 'Projeção limpa. A música continua tocando.';
   case 'lyricsmark':S.lyricsState.unsaved=true;S.log.push(['lyricsmark','']);return 'Início da frase marcado.';
   case 'lyricsstep':S.lyricsState.selected=Math.max(0,Math.min(S.lyricsState.items.length-1,S.lyricsState.selected+(parseInt(a)||1)));S.log.push(['lyricsstep',a]);return 'Sequência atualizada.';
   case 'lyricsmode':S.lyricsState.mode=a;S.log.push(['lyricsmode',a]);return 'Modo atualizado.';
   case 'lyricssave':S.lyricsState.unsaved=false;S.log.push(['lyricssave','']);return 'Cadastro salvo.';
   case 'lyricsdiscard':S.lyricsState.unsaved=false;S.log.push(['lyricsdiscard','']);return 'Rascunho descartado.';
   case 'lyricsrepeat':S.lyricsState.unsaved=true;S.log.push(['lyricsrepeat','']);return 'Ocorrência repetida.';
   case 'lyricsmove':S.lyricsState.selected=Math.max(0,Math.min(S.lyricsState.items.length-1,S.lyricsState.selected+(parseInt(a)||1)));S.lyricsState.unsaved=true;S.log.push(['lyricsmove',a]);return 'Ocorrência movida.';
   case 'aiopen': return 'Assistente IA aberto dentro do layout atual do Lyravoxen.';
   case 'state': return 'Bíblia: pronta\n▶ Próxima: '+(S.next?'preparada':'nenhuma preparada')+' · 📥 '+S.requests.length+' pedidos';
   case 'livejson': return JSON.stringify(live());
   case 'reqpick':{const [id,rep]=a.split('|');const r=S.requests.find(x=>x.id===id);if(!r)return 'Esse pedido não está mais na lista.';
     if(S.next&&rep!=='1')return 'Já existe uma próxima preparada. Escolha "Trocar" para substituí-la.';
     S.next=mkNext(r.videoId,r.name,r.lyrics.startsWith('✅')?'synced':'notfound');S.checkingUntil=Date.now()+1200;S.requests=S.requests.filter(x=>x.id!==id);return 'Próxima preparada: '+r.name+'.';}
   case 'nextconfirm':{if(!S.next)return 'Não há próxima música preparada.';if(Date.now()<S.checkingUntil)return 'Ainda verificando a letra. Espere alguns segundos e toque de novo.';
     if(S.next.status!=='synced')return 'Não há letra encontrada para confirmar. Digite música e autor e toque em Verificar.';S.next=mkNext(S.next.videoId,S.next.title,'library');return '✅ Letra confirmada e salva: Grande é o Senhor — Adhemar (12 frases). Ao tocar a próxima, ela roda no telão.';}
   case 'nextcheck':{if(!S.next)return 'Prepare uma próxima música antes (escolha um pedido ou busque na biblioteca).';const [t,ar]=a.split('\n');S.next=mkNext(S.next.videoId,S.next.title,t?'synced':'notfound');if(t){S.next.track=t;S.next.artist=ar;}return S.next.headline+(t?'\nProcurado: '+t+(ar?' — '+ar:''):'');}
   case 'libsearch':{const w=a.toLowerCase().split(' ').filter(Boolean);return JSON.stringify(S.lib.filter(m=>w.every(x=>m.title.toLowerCase().includes(x))));}
   case 'libpick':{const [id,mode]=a.split('|');const m=S.lib.find(x=>x.id===id);S.next=mkNext(id,m.title,m.lyrics==='sync'?'library':'notfound');if(mode==='play'){S.now={title:m.title,state:'tocando',line:'Santo, santo, santo',nextLine:'Senhor Deus todo-poderoso'};S.next=null;return 'Tocando: '+m.title;}return 'Próxima preparada: '+m.title+'.';}
   case 'playnext':{if(!S.next)return 'Não há próxima música preparada.\n▶ Próxima: nenhuma preparada';S.now={title:S.next.title,state:'tocando',line:'Grande é o Senhor',nextLine:'E digno de louvor'};const w=S.next.warning?' ('+S.next.warning+')':'';S.next=null;return 'Tocando a próxima música…'+w;}
   case 'toggle':{if(!S.now)return 'Nenhuma música carregada.';S.now.state=S.now.state==='tocando'?'pausada':'tocando';return S.now.state==='pausada'?'Música pausada.':'Música tocando.';}
   case 'endlive':S.now=null;S.manual=false;return 'Música encerrada e projeção limpa.';
   case 'cuenext':S.manual=true;if(S.now){S.now.line='E digno de louvor';S.now.nextLine='Na cidade do nosso Deus';}return 'Projeção manual: frase 2 de 12.';
   case 'cueprev':S.manual=true;return 'Projeção manual: frase 1 de 12.';
   case 'auto':S.manual=false;return 'Projeção automática retomada.';
   case 'seek':return 'Posição ajustada ('+a+' s).';
   case 'vol':return a==='mute'?'Som desligado (mudo).':'Volume 80%';
   case 'clearlive':if(S.now){S.now.line='';}S.manual=true;return 'Telão limpo. Toque em "Voltar ao automático" para retomar a letra.';
   case 'nextreject':if(!S.next)return 'Não há próxima música preparada.';S.next.rejected=true;return 'Sugestão descartada. Digite música e autor e toque em Verificar, ou toque em Criar letra.';
   case 'fixnames':if(!S.next)return 'Prepare uma próxima música antes.';{const t=S.next.track;S.next.track=S.next.artist;S.next.artist=t;S.namesRev++;}return 'Nomes corrigidos: '+S.next.artist+' — '+S.next.track+'.';
   case 'lyricsnext':case 'lyricsnow':if(a.trim().length<20)return 'Isso não parece uma letra (poucas linhas). Cole a letra completa.';if(c==='lyricsnow')S.hasText=true;else if(S.next){S.next.status='library';S.next.headline='🟡 Letra só em texto (sem tempos) no catálogo: X.';}S.lastLyrics=a;return '✅ Letra salva ('+a.split('\n').length+' linhas).';
   case 'estimate':S.hasCues=true;return '⏱ Tempos estimados (rascunho): 12 frases.';
   case 'tapstart':S.tap={active:true,marked:0,total:3,nextLine:'Santo, santo, santo'};return 'Marcação por toque iniciada.';
   case 'tapmark':S.tap.marked++;S.tap.nextLine='Senhor Deus';if(S.tap.marked>3){S.tap.active=false;S.hasCues=true;S.recent.unshift({id:'NEW00000001',title:'Música nova — Coral',lyrics:'sync'});return '✅ Salva na biblioteca.';}return 'Estrofe '+S.tap.marked+' marcada.';
   case 'tapundo':S.tap.marked=Math.max(0,S.tap.marked-1);return 'Desfeito.';
   case 'tapfinish':S.tap={active:false,marked:0,total:0,nextLine:''};S.hasCues=true;S.recent.unshift({id:'NEW00000002',title:'Outra nova — Coral',lyrics:'sync'});return '✅ Salva na biblioteca.';
   case 'tapcancel':S.tap={active:false,marked:0,total:0,nextLine:''};return 'Marcação cancelada.';
   case 'audiolevel':return S.level===undefined?'0':S.level;
   case 'onlinelink':return 'https://lyravoxen-pedidos.ferkt319.workers.dev/pedido';
   case 'ref':{S.lastBibleRef=a;const m=a.match(/^(.*?)\s+(\d{1,3})(?:[:.,]\s*(\d{1,3}))?$/);if(m){S.chapter=parseInt(m[2],10);S.bibleNavigation.book=m[1];S.biblePreview.reference=m[1]+' '+m[2]+(m[3]?':'+m[3]:'');S.biblePreview.text=m[3]?'Versículo '+m[3]+' de '+m[1]+' '+m[2]:'Primeiro versículo de '+m[1]+' '+m[2];}return 'Referência processada: '+a;}
   case 'biblebook':{const b=S.bibleBooks.find(x=>x.number===parseInt(a,10));if(!b)return 'Livro inválido.';S.bibleNavigation.book=b.name;S.bibleNavigation.bookNumber=b.number;S.bibleNavigation.chapter=1;S.bibleNavigation.chapterCount=b.chapters;S.bibleNavigation.verse=0;S.bibleNavigation.verseCount=31;S.chapter=1;S.biblePreview.reference=b.name+' 1';S.biblePreview.text='Escolha um versículo';return b.name+' selecionado.';}
   case 'biblechapterselect':S.chapter=parseInt(a,10);S.bibleNavigation.chapter=S.chapter;S.bibleNavigation.verse=0;S.bibleNavigation.verseCount=40;S.biblePreview.reference=S.bibleNavigation.book+' '+S.chapter;S.biblePreview.text='Escolha um versículo';return 'Capítulo '+S.chapter+' selecionado.';
   case 'bibleverse':S.bibleNavigation.verse=parseInt(a,10);S.biblePreview.reference=S.bibleNavigation.book+' '+S.chapter+':'+a;S.biblePreview.text='Versículo '+a+' de '+S.bibleNavigation.book+' '+S.chapter;return 'Versículo '+a+' selecionado.';
   case 'project':return 'Versículo projetado.';
   case 'biblechapter':S.chapter=parseInt(a,10);S.bibleNavigation.chapter=S.chapter;S.biblePreview.reference=S.bibleNavigation.book+' '+S.chapter+':1';S.biblePreview.text='Versículo 1 do capítulo '+S.chapter;return S.bibleNavigation.book+' '+S.chapter+':1 projetado.';
   case 'chnext':S.chapter=(S.chapter||3)+1;S.bibleNavigation.chapter=S.chapter;S.biblePreview.reference=S.bibleNavigation.book+' '+S.chapter+':1';return 'João '+S.chapter+':1 projetado.';
   case 'chprev':S.chapter=(S.chapter||3)-1;S.bibleNavigation.chapter=S.chapter;S.biblePreview.reference=S.bibleNavigation.book+' '+S.chapter+':1';return 'João '+S.chapter+':1 projetado.';
   case 'setnext':{const [rep,...u]=a.split('|');const url=u.join('|');if(!/youtu/.test(url))return 'Esse link não é de um vídeo do YouTube.';if(S.next&&rep!=='1')return 'Já existe uma próxima preparada.';S.next=mkNext('LNK00000001','Vídeo colado','notfound');return 'Próxima preparada: vídeo LNK00000001.';}
   case 'qadd':{const [kind,...v]=a.split('|');const val=v.join('|');if(kind==='url'&&!/youtu/.test(val))return 'Esse link não é de um vídeo do YouTube.';
     if(!S.next){S.next=mkNext('Q'+Math.random().toString(36).slice(2,12),kind+':'+val,'notfound');return 'Próxima preparada: '+val+'.';}
     S.queue.push({id:'Q'+S.queue.length,title:kind+':'+val});if(kind==='req')S.requests=S.requests.filter(r=>r.id!==val);return 'Na fila, posição '+S.queue.length+': '+val+'.';}
   case 'qremove':S.queue.splice(parseInt(a),1);return 'Tirada da fila.';
   case 'qclear':S.queue=[];return 'Fila limpa.';
   case 'autoadvance':S.autoAdvance=!S.autoAdvance;return S.autoAdvance?'Ligado: a próxima música toca sozinha quando a atual terminar.':'Desligado.';
   case 'lyricsfetch':S.lastFetch=a;return '📝 Texto encontrado no Vagalume: Santo — Fernandinho. ✅ Letra salva (8 linhas).';
   default:return 'Comando desconhecido.';
  }
}
const server=http.createServer((req,res)=>{
  const u=new URL(req.url,'http://x');
  if(u.pathname==='/'){res.writeHead(200,{'content-type':'text/html; charset=utf-8'});return res.end(page_html);}
  if(u.pathname==='/qr.png'){
    if(u.searchParams.get('pin')!==S.pin){res.writeHead(401);return res.end('no');}
    S.qrRequested=(S.qrRequested||0)+1;
    res.writeHead(200,{'content-type':'image/png'});return res.end(Buffer.from('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==','base64'));
  }
  if(u.pathname==='/audio'){
    if(u.searchParams.get('pin')!==S.pin){res.writeHead(401,{'content-type':'application/json'});return res.end(JSON.stringify({ok:false,error:'PIN incorreto.'}));}
    res.writeHead(200,{'content-type':'application/octet-stream'}); S.audioOpen=(S.audioOpen||0)+1; S.phase=S.phase||0;
    const t=setInterval(()=>{const b=Buffer.alloc(4800);for(let i=0;i<2400;i++){b.writeInt16LE(Math.round(8000*Math.sin((i+S.phase)*2*Math.PI*440/24000)),i*2);}S.phase+=2400;res.write(b);},100);
    req.on('close',()=>{clearInterval(t);S.audioClosed=(S.audioClosed||0)+1;});
    return;
  }
  if(u.pathname==='/api'){
    if(u.searchParams.get('pin')!==S.pin){res.writeHead(401,{'content-type':'application/json'});return res.end(JSON.stringify({ok:false,error:'PIN incorreto.'}));}
    res.writeHead(200,{'content-type':'application/json; charset=utf-8'});return res.end(JSON.stringify({ok:true,status:handle(u.searchParams.get('c'),u.searchParams.get('a')||'')}));}
  res.writeHead(404);res.end();
}).listen(0);
const base='http://127.0.0.1:'+server.address().port+'/';

const browser=await chromium.launch({args:['--autoplay-policy=no-user-gesture-required']});
const ctx=await browser.newContext({viewport:{width:390,height:900},isMobile:true,hasTouch:true});
const page=await ctx.newPage();
const errors=[]; page.on('pageerror',e=>errors.push(String(e)));
const dialogs=[]; page.on('dialog',d=>{dialogs.push(d.message());d.accept(d.type()==='prompt'?'14':undefined);});
await page.route(/ytimg\.com/,r=>r.fulfill({status:200,contentType:'image/png',body:Buffer.from('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==','base64')}));
const text=async id=>(await page.textContent('#'+id))||'';
const lastCall=c=>[...S.log].reverse().find(x=>x[0]===c);
const liveTab=async key=>page.click('#live-tab-'+key);
const lyricsTab=async key=>page.click('#lyrics-tab-'+key);

// 1) PIN errado e certo
await page.goto(base);
ok(await page.isVisible('#pinbox')&&!(await page.isVisible('#app')),'pede o PIN');
await page.fill('#pin','9999'); await page.click('text=Entrar'); await page.waitForTimeout(400);
ok(await page.isVisible('#pinbox'),'PIN errado volta a pedir o PIN');
await page.fill('#pin','1234'); await page.click('text=Entrar'); await page.waitForSelector('#app',{state:'visible'});
await page.waitForFunction(()=>document.getElementById('st').textContent.includes('Bíblia'),null,{timeout:6000});
ok((await text('st')).includes('Bíblia'),'PIN certo mostra o estado da Bíblia');
ok(remoteLiveSource.includes('await ReloadBibleChapterTextAsync(project ? 1 : null, null);')&&remoteLiveSource.includes('if (project) await ProjectBibleSelectionAsync();'),'seleção de capítulo não projeta; navegação antiga continua');
ok(remoteCommandSource.includes('case "biblebook"')&&remoteCommandSource.includes('case "biblechapterselect"')&&remoteCommandSource.includes('case "bibleverse"')&&remoteCommandSource.includes('case "biblechapter"'),'C# roteia os três seletores e mantém capítulo legado');
ok(bibleWindowSource.includes('selectedVerseStart = 1')&&bibleWindowSource.includes('await ProjectBibleSelectionAsync();'),'localizador do PC seleciona o primeiro versículo para capítulo remoto');
await page.setViewportSize({width:360,height:900});
const mainTabRects=await page.locator('.tabs button').evaluateAll(nodes=>nodes.map(node=>{const r=node.getBoundingClientRect();return {top:r.top,left:r.left,width:r.width};}));
ok(mainTabRects.length===5&&mainTabRects.every(r=>r.width>0&&Math.abs(r.top-mainTabRects[0].top)<2),'as cinco abas principais (Bíblia, Ao vivo, Letras, IA e Ajuda) permanecem na mesma linha em tela de 360 px');
await page.setViewportSize({width:390,height:900});

// Ajuda do controle móvel deve abrir sem comandar player, fila ou sincronização.
await page.click('#t-help');
await page.waitForFunction(()=>document.getElementById('p-help').style.display==='block');
ok((await text('p-help')).includes('O rascunho é isolado pelo vídeo'),'aba Ajuda explica o isolamento dos rascunhos');
ok((await text('p-help')).includes('correspondência ambígua'),'aba Ajuda explica quando não reaproveitar tempos');
ok((await text('p-help')).includes('três colunas')&&(await text('p-help')).includes('seis cartões por página'),'Ajuda explica grade de Letras com três colunas e paginação de seis cartões');
ok((await text('p-help')).includes('Pausar / continuar, Encerrar e Limpar telão'),'Ajuda explica a nova linha de controles do Ao Vivo');
await page.click('#t-bible');
await page.waitForFunction(()=>document.getElementById('p-bible').style.display==='block');
await page.waitForFunction(()=>document.getElementById('biblePreviewReference').textContent==='João 3:16');
ok((await text('biblePreviewText')).includes('Porque Deus amou o mundo'),'prévia bíblica mostra o versículo selecionado');
ok((await text('biblePreviewSource')).includes('prévia local'),'a prévia informa a fonte local');
const bibleGeometry=await page.evaluate(()=>{const qr=document.getElementById('qrbutton'),r=qr.getBoundingClientRect();return {previewHeight:document.getElementById('biblePreviewText').getBoundingClientRect().height,controlsToQr:!!(document.querySelector('.bible-controls').compareDocumentPosition(qr)&Node.DOCUMENT_POSITION_FOLLOWING),qrToPreview:!!(qr.compareDocumentPosition(document.getElementById('bible-preview-card'))&Node.DOCUMENT_POSITION_FOLLOWING),qrHeight:r.height,qrWidth:r.width,chapterPickerAbsent:!document.getElementById('bibleChapterInput')&&!document.getElementById('bibleChapterGo')};});
ok(bibleGeometry.previewHeight>=220&&bibleGeometry.previewHeight<=270,'prévia bíblica ampliada ('+Math.round(bibleGeometry.previewHeight)+' px)');
ok(bibleGeometry.controlsToQr&&bibleGeometry.qrToPreview,'QR fica entre as ações e a prévia');
ok(bibleGeometry.qrHeight>=46&&bibleGeometry.qrWidth>=340,'QR mantém botão original em largura total');
ok(bibleGeometry.chapterPickerAbsent,'atalho numérico Ir para capítulo foi removido');
ok(await page.locator('#bibleBookSelect option').count()===5,'catálogo bíblico carregado');
await page.selectOption('#bibleBookSelect','43');await page.waitForTimeout(100);ok(lastCall('biblebook')[1]==='43','seleciona livro');
await page.selectOption('#bibleChapterSelect','10');await page.waitForTimeout(100);ok(lastCall('biblechapterselect')[1]==='10','seleciona capítulo');
await page.selectOption('#bibleVerseSelect','2');await page.waitForTimeout(100);ok(lastCall('bibleverse')[1]==='2','seleciona versículo');
ok(!S.log.slice(-3).some(x=>x[0]==='project'),'seleção não projeta automaticamente');
await page.locator('#p-bible .bible-controls button').filter({hasText:'Projetar'}).first().click();await page.waitForTimeout(100);ok(lastCall('project')!==undefined,'Projetar confirma a seleção');
await page.fill('#ref','João 10.2');
await page.locator('#p-bible .bible-controls button').filter({hasText:'Projetar'}).first().click();
await page.waitForTimeout(250);
ok(lastCall('ref')[1]==='João 10.2'&&(await text('biblePreviewReference'))==='João 10:2','referência completa com ponto localiza e projeta o versículo informado');
ok(await page.evaluate(()=>document.getElementById('qrbutton').closest('#p-bible')!==null),'QR dos pedidos pertence à aba Bíblia');

// 2) aba Ao vivo vazia
await page.click('#t-live'); await liveTab('requests'); await page.waitForFunction(()=>document.getElementById('reqhead').textContent.includes('(2)'));
ok((await text('nowline')).includes('Nenhuma música tocando'),'sem música: mensagem no telão');
ok((await page.locator('#requestsPanel').getAttribute('open'))===null,'painel de pedidos começa recolhido');
await page.locator('#requestsPanel summary').click();
await liveTab('next');
ok(await page.isVisible('#nextempty')&&!(await page.isVisible('#nextbody')),'sem próxima: orienta a escolher um pedido');
await liveTab('requests');
const reqHtml=await page.innerHTML('#reqlist');
ok(reqHtml.includes('&lt;img')&&!reqHtml.includes('<img src=x'),'nome de pedido malicioso aparece como texto (não vira HTML)');
ok(await page.evaluate(()=>window.__xss===undefined),'nenhum script de pedido foi executado');

// Offline pelo celular: primeiro dispara a ação, depois verifica o prompt exibido.
await page.locator('#reqlist .item').first().locator('button').filter({hasText:'Offline'}).click();
await page.waitForTimeout(250);
const offlinePromptAccepted=dialogs.some(d=>d.includes('Por quantos dias manter esta cópia offline?'));
const offlinePayload=lastCall('reqdownload')?JSON.parse(lastCall('reqdownload')[1]):null;
ok(offlinePromptAccepted,'controle móvel solicita a validade no próprio celular');
ok(offlinePayload&&offlinePayload.requestId==='r1'&&offlinePayload.days===14,'controle envia ao computador os 14 dias escolhidos no celular');
ok(remoteCommandSource.includes('CompleteRemoteRequestOfflineAsync(request, input.Days)'),'comando móvel inicia no computador a rotina offline sem aguardar o download inteiro na conexão HTTP');
ok(remoteCommandSource.includes('PropertyNameCaseInsensitive = true'),'computador reconhece requestId enviado pelo celular sem diferenciar maiúsculas e minúsculas');
ok(remoteCommandSource.includes('_remoteRequestOfflineDownloads.Add(request.Id)'),'controle remoto impede downloads duplicados para o mesmo pedido');
ok(remoteCommandSource.includes('ImportOfflineForRequestAsync(request, days)'),'execução remota reutiliza exatamente a rotina de download já usada pelo desktop');
ok(remoteCommandSource.includes('_remoteRequestOfflineDownloads.Remove(request.Id)'),'trava do pedido é liberada quando o download remoto termina');
ok(remoteCommandSource.includes('Download iniciado no computador'),'controle recebe confirmação explícita de que o PC iniciou o download');
ok(page_html.includes("if(r.offlineStatus){t.appendChild(el('small','',r.offlineStatus));}"),'controle mostra a confirmação de cópia offline no cartão do pedido');
ok(page_html.includes("r.offlinePending?'⏳ Baixando':'⬇ Offline'"),'controle identifica visualmente o download em andamento');

// O prompt de prazo é esperado; zerar o histórico para testar apenas confirmações posteriores.
dialogs.length=0;
// Confirmação final publicada pelo PC: o cartão deve mostrar validade e manter o botão como concluído.
S.requests[0].offline=true;S.requests[0].offlineStatus='✓ CÓPIA OFFLINE PRONTA · válida até 16/12/2026';
const finalOfflineState=live();
await page.evaluate(state=>render(state),finalOfflineState);
ok((await page.locator('#reqlist').innerText()).includes('CÓPIA OFFLINE PRONTA · válida até 16/12/2026'),'celular exibe a confirmação final e a validade informadas pelo PC');
ok(await page.locator('#reqlist .item').first().locator('button').filter({hasText:'✓ Offline'}).isDisabled(),'pedido confirmado não permite disparar outro download');


// Buscar letra por pedido: campos são isolados por cartão e os resultados aparecem no próprio controle.
ok(await page.locator('#reqlist button').filter({hasText:'Buscar letra'}).count()===2,'cada pedido oferece a opção Buscar letra');
await page.locator('#reqlist .item').first().locator('button').filter({hasText:'Buscar letra'}).click();
await page.waitForFunction(()=>{const panel=document.querySelector('#reqlist .request-lyrics-panel');return panel&&panel.style.display==='block'&&panel.dataset.stateLoaded==='1';});
const requestLyricsPanel=page.locator('#reqlist .request-lyrics-panel').first();
ok((await requestLyricsPanel.locator('[data-role="track"]').inputValue())==='Grande é o Senhor','Buscar letra carrega o título do pedido');
ok((await requestLyricsPanel.locator('[data-role="artist"]').inputValue())==='Adhemar','Buscar letra carrega o intérprete');
await requestLyricsPanel.locator('[data-role="track"]').fill('Canção de teste');
await requestLyricsPanel.locator('[data-role="artist"]').fill('Grupo teste');
await requestLyricsPanel.locator('button').filter({hasText:'Buscar versões'}).click();
await page.waitForSelector('#reqlist .request-candidate');
ok(lastCall('reqlyricssearch')!==undefined&&JSON.parse(lastCall('reqlyricssearch')[1]).requestId==='r1','buscar versões envia o pedido selecionado e seus metadados');
ok(await requestLyricsPanel.locator('.request-candidate').count()===2,'resultados de busca são mostrados dentro do pedido correspondente');
await requestLyricsPanel.locator('button').filter({hasText:'Usar esta versão'}).first().click();
await page.waitForFunction(()=>document.getElementById('live-next').style.display==='block');
ok(lastCall('reqlyricsuse')!==undefined&&S.next&&S.next.videoId==='REQ00000001','selecionar uma versão no pedido prepara a música para Próxima');
S.next=null;await liveTab('requests');await page.evaluate(()=>pollLive());
await page.locator('#reqlist .item').first().locator('button').filter({hasText:'Buscar letra'}).click();

// 3) preparar pedido 1 -> verificando -> sugestão de confirmar
await page.locator('#reqlist button').first().click();
await page.waitForFunction(()=>document.getElementById('nextbody').style.display==='block');
ok((await text('nstatus')).includes('Verificando'),'mostra "verificando" enquanto confere a letra');
await page.waitForFunction(()=>document.getElementById('confirmbox').style.display==='block',null,{timeout:6000});
ok((await text('ntitle')).includes('Grande é o Senhor'),'título da próxima');
ok((await text('nextslide')).includes('Na cidade do nosso Deus'),'prévia da letra aparece no mini slide');
ok((await text('conftxt')).includes('Grande é o Senhor — Adhemar'),'sugestão de confirmar cita música e autor');
ok((await page.inputValue('#nt'))==='Grande é o Senhor'&&(await page.inputValue('#na'))==='Adhemar','campos Música/Autor já vêm preenchidos');
ok((await page.getAttribute('#thumb','src')).includes('i.ytimg.com/vi/REQ00000001/'),'miniatura do vídeo');
ok(dialogs.length===0,'preparar sem próxima anterior não pede confirmação');
ok((await text('reqhead')).includes('(1)'),'pedido usado sai da lista');

// 4) confirmar letra
await page.click('#confirmbox button'); await page.waitForFunction(()=>!document.getElementById('confirmbox')||document.getElementById('confirmbox').style.display==='none');
ok((await text('st')).includes('Letra confirmada e salva'),'resultado da confirmação na tela');
await page.waitForFunction(()=>document.getElementById('nstatus').textContent.includes('já cadastrada'));
ok(true,'depois de confirmar a letra passa a "já cadastrada"');
ok((await text('st')).includes('Letra confirmada'),'a mensagem de confirmação não é apagada pela atualização automática');

// 5) tentar preparar outro pedido com próxima existente => pergunta
dialogs.length=0;
await liveTab('requests');
await page.locator('#reqlist button').first().click(); await page.waitForTimeout(500);
ok(dialogs.some(d=>d.includes('Trocar a próxima')),'pede confirmação antes de trocar a próxima');
ok(lastCall('reqpick')[1]==='r2|1','troca enviada com flag de substituição');
// próxima agora sem letra -> aviso ao tocar
await page.waitForFunction(()=>document.getElementById('playbtn').textContent.includes('sem letra'),null,{timeout:6000});
dialogs.length=0; await page.click('#playbtn'); await page.waitForTimeout(500);
ok(dialogs.some(d=>d.includes('Atenção')&&d.includes('sem letra cadastrada')),'tocar sem letra mostra o aviso');
await page.waitForFunction(()=>document.getElementById('nowinfo').textContent.includes('tocando'));
ok(true,'começou a tocar');
ok((await text('nowline')).includes('Grande é o Senhor')&&(await text('nownext')).includes('E digno de louvor'),'telão mostra a frase atual e a próxima');
ok(await page.isVisible('#nextempty'),'depois de tocar a próxima some do cartão');

// 6) frases manuais e voltar ao automático
ok(!(await page.isVisible('#autobtn')),'botão "voltar ao automático" escondido no modo automático');
await page.click('text=Frase ▶'); await page.waitForFunction(()=>document.getElementById('autobtn').style.display==='block');
ok((await text('nowinfo')).includes('modo manual'),'mostra modo manual');
await page.click('#autobtn'); await page.waitForFunction(()=>document.getElementById('autobtn').style.display==='none');
ok(lastCall('auto')!==undefined,'voltar ao automático');

// 7) volume e avançar
await page.click('text=⏪ −10 s'); await page.waitForTimeout(200); ok(lastCall('seek')[1]==='-10','voltar 10 s');
await page.click('text=+10 s ⏩'); await page.waitForTimeout(200); ok(lastCall('seek')[1]==='10','avançar 10 s');
await page.click('text=🔊 +'); await page.waitForTimeout(200); ok(lastCall('vol')[1]==='10','volume +');
await page.click('text=🔉 −'); await page.waitForTimeout(200); ok(lastCall('vol')[1]==='-10','volume −');
await page.click('text=🔇 Mudo'); await page.waitForTimeout(200); ok(lastCall('vol')[1]==='mute'&&(await text('st')).includes('mudo'),'mudo');

// 8) pausar / continuar
await page.click('text=⏯ Pausar / continuar'); await page.waitForFunction(()=>document.getElementById('nowinfo').textContent.includes('pausada'));
ok(true,'pausar atualiza o estado');

// 9) biblioteca: buscar e escolher
await liveTab('library');
ok((await page.locator('#libraryPanel').getAttribute('open'))===null,'painel da biblioteca começa recolhido');
await page.locator('#libraryPanel summary').click();
await page.fill('#lq','santo'); await page.click('text=🔍 Buscar'); await page.waitForSelector('#liblist .item');
ok((await page.locator('#liblist .item').count())===1&&(await text('liblist')).includes('letra sincronizada'),'busca na biblioteca mostra o resultado e a situação da letra');
dialogs.length=0; await page.click('#liblist button:has-text("Próxima")'); await page.waitForFunction(()=>document.getElementById('nextbody').style.display==='block');
ok(lastCall('libpick')[1]==='LIB00000001|next'&&dialogs.length===0&&await page.evaluate(()=>document.getElementById('live-next').style.display==='block'),'biblioteca: preparar como próxima muda automaticamente para a subaba Próxima');
await liveTab('library');
dialogs.length=0; await page.click('#liblist button:has-text("Tocar já")'); await page.waitForTimeout(500);
ok(dialogs.some(d=>d.includes('Tocar esta música agora')&&d.includes('será trocada')),'tocar já pede confirmação e avisa que troca a atual');
ok(lastCall('libpick')[1]==='LIB00000001|play','biblioteca: tocar já');
await page.fill('#lq','zzzz'); await page.click('text=🔍 Buscar'); await page.waitForFunction(()=>document.getElementById('liblist').textContent.includes('Nada encontrado'));
ok(true,'busca sem resultado informa');

// 10) encerrar
dialogs.length=0; await page.click('text=⏹ Encerrar'); await page.waitForTimeout(500);
ok(dialogs.some(d=>d.includes('Encerrar')),'encerrar pede confirmação');
await page.waitForFunction(()=>document.getElementById('nowline').textContent.includes('Nenhuma música tocando'));
ok(true,'encerrar limpa o telão');

// 11) verificar com nomes digitados
await liveTab('library');
await page.fill('#lq','reconstr'); await page.click('text=🔍 Buscar'); await page.waitForSelector('#liblist .item');
await page.click('#liblist button:has-text("Próxima")'); await page.waitForFunction(()=>document.getElementById('nextbody').style.display==='block');
await page.fill('#nt','Reconstrução'); await page.fill('#na','Eliã Oliveira'); await page.click('text=🔎 Verificar com estes nomes'); await page.waitForTimeout(500);
ok(lastCall('nextcheck')[1]==='Reconstrução\nEliã Oliveira','verificar envia música e autor digitados separados por linha');
ok((await text('st')).includes('Procurado: Reconstrução — Eliã Oliveira'),'resposta da verificação aparece');

// 12) bíblia continua funcionando
await page.click('#t-bible'); await page.fill('#ref','João 3 16'); await page.locator('#p-bible button').filter({hasText:'Projetar'}).click(); await page.waitForTimeout(300);
ok(lastCall('ref')[1]==='João 3 16','aba Bíblia continua enviando a referência');


// 12b) novidades: limpar telão, não usar / criar letra, nomes, marcação por toque, salvas
await page.click('#t-live'); await liveTab('next');
S.now={title:'Grande é o Senhor — Adhemar',state:'tocando',line:'Grande é o Senhor',nextLine:'E digno de louvor'}; S.manual=false; S.hasCues=true; S.hasText=false;
S.next=mkNext('REQ00000077','Santo — Fernandinho','synced'); S.checkingUntil=0; S.next.track='Fernandinho'; S.next.artist='Santo';
await page.waitForFunction(()=>document.getElementById('confirmbox').style.display==='block',null,{timeout:6000});
// salvas recentes (e texto malicioso só como texto)
ok((await text('recentlist')).includes('Aleluia <b>x</b> — Coral'),'últimas salvas listadas (texto, não HTML)');
ok((await page.locator('#recentlist b').count())===0,'sem HTML injetado na lista de salvas');
// limpar telão permanece depois de Encerrar, na mesma linha de Pausar/continuar
const liveActionLabels=await page.locator('#live-end-row button').allTextContents();
ok(liveActionLabels.length===3&&liveActionLabels[0].includes('Pausar / continuar')&&liveActionLabels[1].includes('Encerrar')&&liveActionLabels[2].includes('Limpar telão'),'Ao Vivo reúne Pausar, Encerrar e Limpar telão na mesma linha e nessa ordem');
ok(await page.locator('#live-clear').evaluate(node=>node.parentElement.id==='live-end-row'),'Limpar telão não permanece numa linha isolada');
ok((await page.locator('#live-pause').getAttribute('onclick'))==="act('toggle')"&&(await page.locator('#live-end').getAttribute('onclick')).includes("ask('endlive'")&&(await page.locator('#live-clear').getAttribute('onclick')).includes("ask('clearlive'"),'os três botões conservam seus comandos originais');
dialogs.length=0; await page.click('#live-clear'); await page.waitForTimeout(400);
ok(dialogs.some(d=>d.includes('Limpar o telão')),'limpar telão pede confirmação');
ok(lastCall('clearlive')!==undefined,'comando clearlive enviado');
await page.waitForFunction(()=>document.getElementById('autobtn').style.display==='block'); ok(true,'depois de limpar aparece "Voltar ao automático"');
await page.click('#autobtn'); await page.waitForFunction(()=>document.getElementById('autobtn').style.display==='none');
// trocar campos (client) e corrigir nomes (servidor)
ok((await page.inputValue('#nt'))==='Fernandinho'&&(await page.inputValue('#na'))==='Santo','campos vêm (errados) do computador');
await page.click('text=⇄ Trocar campos'); ok((await page.inputValue('#nt'))==='Santo'&&(await page.inputValue('#na'))==='Fernandinho','⇄ troca música e intérprete');
await page.click('text=✨ Corrigir nomes'); await page.waitForTimeout(600);
ok(lastCall('fixnames')!==undefined,'✨ Corrigir nomes chama o computador');
await page.waitForFunction(()=>document.getElementById('nt').value==='Santo'&&document.getElementById('na').value==='Fernandinho',null,{timeout:6000}); ok(true,'campos são atualizados com os nomes corrigidos pelo computador');
// não usar a sugestão
await page.click('#confirmbox button:has-text("Não usar")'); await page.waitForFunction(()=>document.getElementById('rejectedtxt').style.display==='block');
ok(await page.evaluate(()=>document.getElementById('confirmbox').style.display==='none'),'"Não usar" esconde a sugestão e mostra a explicação');
// criar letra pelo celular (próxima)
await page.click('#createbtn'); ok(await page.isVisible('#pastepanel'),'✎ Criar letra abre a caixa de colar');
await page.fill('#pastebox','curta'); await page.click('text=💾 Salvar letra'); await page.waitForTimeout(300);
ok((await text('st')).includes('Cole a letra completa'),'letra curta demais é recusada no celular'); ok(await page.isVisible('#pastepanel'),'caixa continua aberta');
const longLyrics='Santo, santo, santo\nSenhor Deus todo-poderoso\n\nA terra e o céu\ncheios estão da tua glória\n';
await page.fill('#pastebox',longLyrics); await page.click('text=💾 Salvar letra'); await page.waitForTimeout(600);
ok(lastCall('lyricsnext')[1]===longLyrics,'letra com acentos e quebras de linha chega inteira ao computador');
ok(!(await page.isVisible('#pastepanel'))&&(await page.inputValue('#pastebox'))==='','caixa fecha e limpa depois de salvar');
// música tocando sem tempos: estimar / marcar por toque
S.hasCues=false; S.hasText=true; S.tap={active:false,marked:0,total:0,nextLine:''};
await page.waitForFunction(()=>document.getElementById('nolyrics').style.display==='block',null,{timeout:6000});
ok((await text('nolyricstxt')).includes('em texto, sem tempos')&&await page.isVisible('#b-estimate')&&!(await page.isVisible('#b-paste-now')),'sem tempos: oferece estimar e marcar (e não colar)');
await page.click('#b-estimate'); await page.waitForFunction(()=>document.getElementById('nolyrics').style.display==='none'); ok(lastCall('estimate')!==undefined,'⏱ Estimar tempos');
S.hasCues=false; S.hasText=false; await page.waitForFunction(()=>document.getElementById('b-paste-now').style.display==='block',null,{timeout:6000}); ok(true,'sem texto: oferece colar a letra desta música');
await page.click('#b-paste-now'); ok((await text('pastehint')).includes('está tocando'),'colar para a música que toca agora');
await page.fill('#pastebox',longLyrics); await page.click('text=💾 Salvar letra'); await page.waitForTimeout(600); ok(lastCall('lyricsnow')!==undefined,'letra da música atual enviada');
await page.waitForFunction(()=>document.getElementById('b-tapstart').style.display==='block',null,{timeout:6000});
await page.click('#b-tapstart'); await page.waitForFunction(()=>document.getElementById('tappanel').style.display==='block');
ok((await text('taptxt')).includes('Estrofe 1 de 3')&&(await text('taptxt')).includes('Santo, santo, santo'),'painel de toque mostra a estrofe e o início dela');
await page.click('#tapbig'); await page.waitForTimeout(500); ok((await text('taptxt')).includes('Estrofe 2 de 3'),'toque avança a estrofe');
await page.click('text=↩ Desfazer'); await page.waitForTimeout(500); ok((await text('taptxt')).includes('Estrofe 1 de 3'),'desfazer volta uma estrofe');
S.tap.marked=3; await page.waitForFunction(()=>document.getElementById('tapbig').textContent.includes('CONCLUIR'),null,{timeout:6000}); ok(true,'depois da última estrofe o botão vira CONCLUIR');
await page.click('#tapbig'); await page.waitForFunction(()=>document.getElementById('tappanel').style.display==='none',null,{timeout:6000});
await page.waitForFunction(()=>document.getElementById('recentlist').textContent.includes('Música nova'),null,{timeout:6000}); ok(true,'música cadastrada pelo celular aparece em "Últimas salvas"');
S.hasCues=true; S.tap={active:false,marked:0,total:0,nextLine:''};


// 12c) som do computador no celular
S.level='55'; await page.click('#t-live'); await liveTab('more'); await page.waitForFunction(()=>document.getElementById('vu').style.width==='55%',null,{timeout:4000});
ok((await text('vutxt')).includes('saindo som'),'medidor mostra que está saindo som no PC');
S.level='0'; await page.waitForFunction(()=>document.getElementById('vu').style.width==='0%',null,{timeout:4000});
ok((await text('vutxt')).includes('Silêncio'),'medidor mostra silêncio');
S.level='ERR:formato de áudio não suportado'; await page.waitForFunction(()=>document.getElementById('vutxt').textContent.includes('Não consegui medir'),null,{timeout:4000});
ok((await text('vutxt')).includes('formato de áudio'),'erro de captura aparece com o motivo'); S.level='40';
ok((await text('audiobtn')).includes('DESLIGADO'),'botão de áudio começa desligado');
await page.click('#audiobtn'); await page.waitForFunction(()=>window.aud&&window.aud.chunks>=6,null,{timeout:6000});
ok((await text('audiobtn')).includes('LIGADO'),'botão mostra LIGADO ao ouvir');
const stats=await page.evaluate(()=>({chunks:aud.chunks,dropped:aud.dropped,state:aud.ctx.state,time:aud.ctx.currentTime,next:aud.next}));
ok(stats.chunks>=6&&stats.dropped===0,'blocos de áudio chegam e são agendados sem descartes: '+JSON.stringify(stats));
ok(stats.next>stats.time&&stats.next-stats.time<1.5,'atraso fica abaixo de 1,5 s (ao vivo): '+(stats.next-stats.time).toFixed(2));
await page.click('#audiobtn'); await page.waitForTimeout(500);
ok((await text('audiobtn')).includes('DESLIGADO'),'desligar volta ao estado desligado');
ok((S.audioClosed||0)>=1,'ao desligar a conexão de áudio é fechada (o PC deixa de enviar)');
S.pin='0000'; await page.click('#audiobtn'); await page.waitForFunction(()=>document.getElementById('st').textContent.includes('O áudio parou'),null,{timeout:4000});
ok((await text('st')).includes('PIN incorreto')&&(await text('audiobtn')).includes('DESLIGADO'),'PIN errado no áudio: avisa e fica desligado'); S.pin='1234';
await page.evaluate(()=>{localStorage.setItem('lyra-pin','1234');pin='1234';show();});


// 12d) link colado, fila, tocar sozinha, buscar texto
S.next=null; S.queue=[]; S.requests=[{id:'rq1',name:'Pedido um',group:'Jovens',videoId:'REQ00000011',lyrics:'🟡 Letra só em texto'}]; S.now={title:'Tocando — X',state:'tocando',line:'linha',nextLine:'outra'}; S.hasCues=false; S.hasText=false; S.tap={active:false,marked:0,total:0,nextLine:''};
await liveTab('next');
await page.waitForFunction(()=>document.getElementById('nextempty').style.display!=='none',null,{timeout:6000});
await page.fill('#nl','isso não é link'); await page.click('text=▶ Como próxima'); await page.waitForTimeout(400);
ok((await text('st')).includes('Esse link não é')&&(await page.inputValue('#nl'))==='isso não é link','link inválido: avisa e mantém o texto digitado');
await page.fill('#nl','https://youtu.be/abcdefghijk'); dialogs.length=0; await page.click('text=▶ Como próxima'); await page.waitForTimeout(500);
ok(lastCall('setnext')[1]==='0|https://youtu.be/abcdefghijk'&&dialogs.length===0,'link vira a próxima (sem próxima antes: sem confirmação)');
ok((await page.inputValue('#nl'))==='','campo do link é limpo depois de usar');
await page.waitForFunction(()=>document.getElementById('nextbody').style.display==='block'); ok(true,'a próxima aparece no cartão');
await page.fill('#nl','https://youtu.be/zzzzzzzzzzz'); dialogs.length=0; await page.click('text=▶ Como próxima'); await page.waitForTimeout(500);
ok(dialogs.some(d=>d.includes('Trocar a próxima'))&&lastCall('setnext')[1]==='1|https://youtu.be/zzzzzzzzzzz','com próxima já preparada: pede confirmação e troca');
await page.fill('#nl','https://youtu.be/qqqqqqqqqqq'); await page.click('text=➕ Na fila'); await page.waitForTimeout(500);
ok(lastCall('qadd')[1]==='url|https://youtu.be/qqqqqqqqqqq','➕ Na fila envia o link');
await page.waitForFunction(()=>document.getElementById('queuecard').style.display==='block',null,{timeout:6000});
ok((await text('queuehead')).includes('(1)')&&(await text('queuelist')).includes('1. url:https://youtu.be/qqqqqqqqqqq'),'fila aparece com a música');
await liveTab('requests');
await page.locator('#reqlist button:has-text("Fila")').first().click(); await page.waitForTimeout(400);
ok(lastCall('qadd')[1]==='req|rq1','pedido ➕ Fila');
await page.waitForFunction(()=>document.getElementById('queuehead').textContent.includes('(2)'),null,{timeout:6000}); ok(true,'fila com 2 músicas');
await liveTab('library');
await page.click('#liblist button:has-text("Fila")').catch(()=>{});
await page.fill('#lq','santo'); await page.click('text=🔍 Buscar'); await page.waitForSelector('#liblist .item');
await page.locator('#liblist button:has-text("Fila")').first().click(); await page.waitForTimeout(400); ok(lastCall('qadd')[1]==='LIB00000001'.replace(/^/,'lib|'),'biblioteca ➕ Fila');
await liveTab('queue');
await page.locator('#queuelist button:has-text("✖")').first().click(); await page.waitForTimeout(500); ok(lastCall('qremove')[1]==='0','✖ tira da fila');
dialogs.length=0; await page.click('text=🗑 Limpar fila'); await page.waitForTimeout(500); ok(dialogs.some(d=>d.includes('Limpar a fila'))&&lastCall('qclear')!==undefined,'limpar fila pede confirmação');
await page.waitForFunction(()=>document.getElementById('queuecard').style.display==='none',null,{timeout:6000}); ok(true,'fila vazia some');
// tocar a próxima sozinha
await liveTab('next');
ok((await text('advbtn')).includes('DESLIGADO'),'tocar sozinha começa desligado'); await page.click('#advbtn'); await page.waitForFunction(()=>document.getElementById('advbtn').textContent.includes('LIGADO')&&!document.getElementById('advbtn').textContent.includes('DESLIGADO'),null,{timeout:6000}); ok(true,'ligar tocar sozinha');
// buscar texto automático (só com chave)
ok(!(await page.isVisible('#fetchbtn'))&&!(await page.isVisible('#b-fetch-now')),'sem chave do Vagalume: botões de buscar texto escondidos');
S.canFetchText=true; await page.waitForFunction(()=>document.getElementById('fetchbtn').style.display==='block'&&document.getElementById('b-fetch-now').style.display==='block',null,{timeout:6000}); ok(true,'com chave: botões de buscar texto aparecem (próxima e música atual)');
await page.fill('#nt','Santo'); await page.fill('#na','Fernandinho'); await page.click('#fetchbtn'); await page.waitForTimeout(500);
ok(lastCall('lyricsfetch')[1]==='next|Santo\nFernandinho'&&(await text('st')).includes('Vagalume'),'buscar texto da próxima envia música e intérprete');
await liveTab('more');
await page.click('#b-fetch-now'); await page.waitForTimeout(500); ok(lastCall('lyricsfetch')[1]==='now|','buscar texto da música que toca');
S.canFetchText=false; S.hasCues=true; S.next=null; S.queue=[];


// 12e) corrigir: capítulo da Bíblia, limpar telão como na Bíblia, busca no topo, QR dos pedidos online
await page.click('#t-bible'); S.chapter=3;S.bibleNavigation.chapter=3;
await page.click('text=Capítulo ▶'); await page.waitForTimeout(400); ok(lastCall('chnext')!==undefined&&(await text('st')).includes('João 4:1 projetado'),'Capítulo ▶ chega ao computador e mostra o resultado');
await page.click('text=◀ Capítulo'); await page.waitForTimeout(400); ok(lastCall('chprev')!==undefined&&(await text('st')).includes('João 3:1 projetado'),'◀ Capítulo funciona');
ok(await page.evaluate(()=>document.getElementById('qrbutton').closest('#p-bible')!==null),'QR está restrito à aba Bíblia');
ok(await page.locator('#qrbutton').count()===1,'há somente um botão de QR no controle remoto');
// QR
await page.click('text=📲 QR code dos pedidos online'); await page.waitForFunction(()=>document.getElementById('qrover').style.display==='block');
ok((await text('qrlink')).includes('lyravoxen-pedidos.ferkt319.workers.dev/pedido'),'o link dos pedidos online aparece junto do QR code');
await page.waitForFunction(()=>document.getElementById('qrimg').complete&&document.getElementById('qrimg').naturalWidth>0); ok((S.qrRequested||0)>=1,'a imagem do QR code é pedida ao computador (com o PIN)');
await page.click('#qrover'); await page.waitForFunction(()=>document.getElementById('qrover').style.display==='none'); ok(true,'tocar fecha o QR code');
S.pin='0000'; await page.click('text=📲 QR code dos pedidos online'); await page.waitForTimeout(500); ok((await page.evaluate(()=>document.getElementById('qrover').style.display))!=='block','PIN errado: o QR code NÃO abre (e nada fica por cima da tela)'); S.pin='1234'; await page.evaluate(()=>{localStorage.setItem('lyra-pin','1234');pin='1234';show();});
await page.click('#t-live');
await page.click('#t-live');
const order=await page.evaluate(()=>{const ids=['nowline','nl','nextempty','reqhead','liblist','audiobtn'];return ids.every((id,i)=>ids.slice(i+1).every(next=>!!(document.getElementById(id).compareDocumentPosition(document.getElementById(next))&Node.DOCUMENT_POSITION_FOLLOWING)));});
ok(order,'ordem: telão, link/próxima, pedidos, biblioteca e som auxiliar');
ok(await page.locator('#requestsPanel').count()===1&&await page.locator('#libraryPanel').count()===1,'pedidos e biblioteca têm painéis recolhíveis');
await liveTab('requests');
await page.evaluate(()=>{document.getElementById('requestsPanel').open=false;});
ok((await page.locator('#requestsPanel').getAttribute('open'))===null,'painel de pedidos pode iniciar recolhido');
await page.locator('#requestsPanel summary').click();
ok((await page.locator('#requestsPanel').getAttribute('open'))!==null,'painel de pedidos pode ser expandido');
await liveTab('library');
await page.evaluate(()=>{document.getElementById('libraryPanel').open=false;});
ok((await page.locator('#libraryPanel').getAttribute('open'))===null,'painel da biblioteca pode iniciar recolhido');
await page.locator('#libraryPanel summary').click();
ok((await page.locator('#libraryPanel').getAttribute('open'))!==null,'painel da biblioteca pode ser expandido');
await liveTab('next');
dialogs.length=0; await page.click('text=🧹 Limpar telão'); await page.waitForTimeout(400);
ok(dialogs.some(d=>d.includes('Limpar o telão')),'limpar telão (Ao vivo) continua pedindo confirmação'); ok(lastCall('clearlive')!==undefined,'limpar telão chama o computador');
await page.click('#autobtn').catch(()=>{});
// 12f) fluxo completo de letras pelo controle remoto
S.pin='1234'; S.lyricsState.unsaved=true; S.lyricsState.selected=0;
await page.click('#t-lyrics');
await lyricsTab('prepare');
await page.waitForFunction(()=>document.getElementById('lyrics-search-title').disabled===false);
await page.fill('#lyrics-search-title','Canção de teste');
await lyricsTab('blocks');
await page.waitForSelector('#lyricslist .lyric-block');
ok(await page.isEnabled('#b-lyrics-build'),'controle remoto mantém ação de regenerar cartões quando há letra-fonte');
await page.click('#b-lyrics-build'); await page.waitForTimeout(250);
ok(lastCall('lyricsbuild')!==undefined&&S.lyricsBuildRequested,'celular solicita atualização dos cartões no computador');
const lyricsGridDisplay=await page.locator('#lyricslist').evaluate(node=>getComputedStyle(node).display);
ok(lyricsGridDisplay==='grid','controle Letras apresenta os blocos numa grade de cartões');
const gridColumnCount=await page.locator('#lyricslist').evaluate(node=>getComputedStyle(node).gridTemplateColumns.split(' ').length);
ok(gridColumnCount===3,'grade de letras ocupa três colunas em tela móvel');
await page.evaluate(()=>renderRemoteLyricsBlocks(Array.from({length:7},(_,i)=>({index:i,text:'Bloco '+(i+1)})),0));
ok(await page.locator('#lyricslist .lyric-block').count()===6,'a primeira página preenche duas linhas de três cartões');
await page.click('#lyrics-page-next');
ok(await page.locator('#lyricslist .lyric-block').count()===1&&(await text('lyrics-page-info')).includes('Página 2 de 2'),'a segunda página mantém o sétimo cartão sem criar coluna lateral vazia');
await page.locator('#lyricslist .lyric-block').first().click(); await page.waitForTimeout(200);
ok(lastCall('lyricsproject')[1]==='6','cartão da segunda página preserva o índice global para projetar o sétimo bloco');
S.lyricsState.selected=0; await page.evaluate(()=>pollLive()); await page.waitForFunction(()=>document.querySelectorAll('#lyricslist .lyric-block').length===2);
ok(await page.isVisible('#b-lyrics-clear'),'controle Letras mostra o botão dedicado para sair da projeção');
const cardsText=await page.locator('#lyricslist').innerText();
ok(cardsText.includes('Verso de teste')&&cardsText.includes('1')&&!/Parte|ocorrência|REVISAR|AGUARDANDO MARCAÇÃO|00:10|Pendente|Marcado/.test(cardsText),'cartões mostram somente número e letra, sem rótulos de seção, tempo ou status');
ok((await text('lyricsdetails'))==='Grupo teste'&&!(await text('lyricsdetails')).includes('Autor teste'),'Letras remotas mostram somente o intérprete, sem expor autor/compositor');
ok((await page.inputValue('#lyrics-search-title'))==='Canção de teste'&&(await page.inputValue('#lyrics-search-artist'))==='Grupo teste','pesquisa remota pré-preenche título e intérprete da música atual');
await lyricsTab('prepare');
await page.fill('#lyrics-search-title','Canção de teste'); await page.fill('#lyrics-search-artist','Grupo teste');
await page.press('#lyrics-search-title','Enter'); await page.waitForSelector('#lyrics-search-results .lyric-result');
ok(lastCall('lyricssearch')[1]===JSON.stringify({title:'Canção de teste',artist:'Grupo teste'}),'controle envia título e intérprete à pesquisa online LRCLIB');
ok(await page.locator('#lyrics-search-results .lyric-result').count()===2&&(await text('lyrics-search-status')).includes('2 versões'),'controle mostra prévias e versões encontradas');
await page.locator('#lyrics-search-results .lyric-result').first().locator('button:has-text("Importar letra + tempos")').click(); await page.waitForTimeout(250);
ok(lastCall('lyricsuse')[1]==='0|timed','importar letra com tempos envia a versão escolhida ao computador');
ok((await text('lyrics-search-status')).includes('✅'),'resultado importado aparece no rascunho');
await page.click('#b-lyrics-search'); await page.waitForSelector('#lyrics-search-results .lyric-result');
await page.locator('#lyrics-search-results .lyric-result').nth(1).locator('button:has-text("Importar texto")').click(); await page.waitForTimeout(250);
ok(lastCall('lyricsuse')[1]==='1|text','importar somente texto envia a versão escolhida ao computador');
ok((await text('lyricsposition'))==='Bloco 1 de 2 · toque em qualquer cartão para projetar.','Remote mostra a posição do bloco selecionado e a quantidade total');
await lyricsTab('blocks');
await page.locator('#lyricslist .lyric-block').first().click(); await page.waitForTimeout(250);
ok(lastCall('lyricsproject')[1]==='0','tocar num slide projeta o bloco selecionado');
await page.click('#b-lyrics-clear'); await page.waitForTimeout(250);
ok(lastCall('lyricsclear')!==undefined&&S.lyricsClearRequested,'sair da projeção limpa o telão sem encerrar a música');
await lyricsTab('sync');
ok(await page.isEnabled('#b-lyrics-save')&&await page.isEnabled('#b-lyrics-discard'),'ações salvar e descartar habilitadas quando existe rascunho');
ok(await page.isEnabled('#b-lyrics-mark'),'bloco selecionado com música tocando habilita marcar início');
await page.click('#b-lyrics-mark'); await page.waitForTimeout(250);
ok(lastCall('lyricsmark')!==undefined,'marcar início do bloco envia comando ao computador');
S.lyricsState.canMark=false; await page.evaluate(()=>pollLive());
await page.waitForFunction(()=>document.getElementById('b-lyrics-mark').disabled);
ok(true,'marcar início fica desabilitado quando não há reprodução/bloco marcável');
S.lyricsState.canMark=true; await page.evaluate(()=>pollLive());
await page.waitForFunction(()=>!document.getElementById('b-lyrics-mark').disabled);
await page.click('#b-lyrics-repeat'); await page.waitForTimeout(250);
ok(lastCall('lyricsrepeat')!==undefined,'repetir bloco envia comando ao computador');
await lyricsTab('blocks');
await page.locator('#lyricslist .lyric-block').nth(1).click(); await page.waitForTimeout(250);
ok(lastCall('lyricsproject')[1]==='1','selecionar o segundo cartão envia o índice global correto');
ok((await text('lyricsposition')).startsWith('Bloco 2 de 2'),'posição remota acompanha a seleção do segundo bloco');
await lyricsTab('sync');
ok(await page.isEnabled('#b-lyrics-up'),'segundo bloco selecionado habilita mover para cima');
await page.click('#b-lyrics-up'); await page.waitForTimeout(250);
ok(lastCall('lyricsmove')[1]==='-1','mover bloco para cima envia comando e atualiza a seleção');
await page.click('#b-lyrics-down'); await page.waitForTimeout(250);
ok(lastCall('lyricsmove')[1]==='1','mover bloco para baixo envia comando');
await page.click('#b-lyrics-save'); await page.waitForTimeout(400);
ok(lastCall('lyricssave')!==undefined,'salvar cadastro conclui o rascunho no PC');
await page.waitForFunction(()=>document.getElementById('b-lyrics-save').disabled,null,{timeout:5000});
S.lyricsState.unsaved=true; await page.evaluate(()=>pollLive());
await page.waitForFunction(()=>!document.getElementById('b-lyrics-discard').disabled,null,{timeout:5000});
dialogs.length=0; await page.click('#b-lyrics-discard'); await page.waitForTimeout(400);
ok(dialogs.some(d=>d.includes('Descartar todas as alterações'))&&lastCall('lyricsdiscard')!==undefined,'descartar rascunho pede confirmação e restaura a versão salva');

// Pesquisa externa abre uma busca no navegador com título e intérprete, sem scraping.
await lyricsTab('prepare');
await page.evaluate(()=>{window.__externalSearchOpened='';window.open=(url)=>{window.__externalSearchOpened=url;return null;};});
await page.click('#b-lyrics-web-search');
const externalSearchUrl=await page.evaluate(()=>window.__externalSearchOpened);
ok(externalSearchUrl.startsWith('https://www.google.com/search?q=')&&decodeURIComponent(externalSearchUrl).includes('Canção de teste')&&decodeURIComponent(externalSearchUrl).includes('Grupo teste'),'pesquisar externamente abre o navegador com título e intérprete');
ok((await text('lyrics-web-search-status')).includes('Copie a letra'),'controle orienta copiar manualmente a letra e voltar para colar');

// Campo de colagem valida o texto mínimo antes de chamar o computador.
await page.fill('#lyrics-external-paste','texto curto');
const pasteCallsBefore=S.log.filter(x=>x[0]==='lyricspaste').length;
await page.click('#b-lyrics-paste');
await page.waitForTimeout(150);
ok(S.log.filter(x=>x[0]==='lyricspaste').length===pasteCallsBefore,'texto curto é recusado no celular sem enviar ao computador');

// Texto completo e quebras de linha chegam intactos ao Estúdio, geram cartões e permanecem como rascunho.
const externalLyrics='Verso um completo\nlinha dois do verso\n\nRefrão da canção\nlinha seguinte do refrão\n\nPonte final\nmais uma linha da ponte';
await page.fill('#lyrics-external-paste',externalLyrics);
await page.click('#b-lyrics-paste');
await page.waitForFunction(()=>document.getElementById('lyrics-external-paste').value==='',null,{timeout:5000});
ok(S.lastLyricsPaste===externalLyrics,'letra colada é enviada exatamente com as quebras de linha originais');
ok((await text('lyrics-paste-status')).includes('4 cartões gerados'),'controle confirma geração dos cartões no computador');
ok(await page.isEnabled('#b-lyrics-save'),'letra colada permanece como rascunho e pode ser salva após conferência');

S.lyricsState.unsaved=true; await page.evaluate(()=>pollLive());

// 12g) letra sincronizada salva: controle remoto só projeta, não edita
await lyricsTab('sync');
S.lyricsState.synchronized=true; S.lyricsState.canMark=true; S.lyricsState.unsaved=true;
await page.evaluate(()=>pollLive());
await page.waitForFunction(()=>document.getElementById('lyricsstatus').textContent.includes('letra sincronizada salva'));
ok(await page.isDisabled('#lyrics-search-title')&&await page.isDisabled('#lyrics-search-artist'),'música sincronizada bloqueia pesquisa de letras no celular');
ok(await page.isDisabled('#lyrics-external-paste')&&await page.isDisabled('#b-lyrics-paste'),'música sincronizada bloqueia colagem/geração de blocos no celular');
ok(await page.isDisabled('#b-lyrics-search')&&await page.isDisabled('#b-lyrics-web-search'),'música sincronizada bloqueia pesquisa online e externa no celular');
ok(await page.isDisabled('#b-lyrics-save')&&await page.isDisabled('#b-lyrics-discard'),'música sincronizada bloqueia salvar/descartar rascunhos no celular');
ok(await page.isDisabled('#b-lyrics-mark')&&await page.isDisabled('#b-lyrics-repeat')&&await page.isDisabled('#b-lyrics-up')&&await page.isDisabled('#b-lyrics-down'),'música sincronizada bloqueia marcação e alteração da sequência no celular');
await lyricsTab('blocks');
ok(await page.isEnabled('#b-lyrics-clear')&&await page.isEnabled('#lyricslist .lyric-block'),'música sincronizada mantém limpeza do telão e cartões de projeção disponíveis');
const projectCountBeforeLock=S.log.filter(x=>x[0]==='lyricsproject').length;
await page.locator('#lyricslist .lyric-block').first().click(); await page.waitForTimeout(200);
ok(S.log.filter(x=>x[0]==='lyricsproject').length>projectCountBeforeLock,'cartão de música sincronizada continua projetando no celular');
await page.click('#b-lyrics-clear'); await page.waitForTimeout(200);
ok(lastCall('lyricsclear')!==undefined,'limpar projeção continua disponível quando a letra está protegida');
S.lyricsState.synchronized=false; await page.evaluate(()=>pollLive());
await page.waitForFunction(()=>!document.getElementById('lyrics-search-title').disabled);

// Pedido: colar letra na ficha e encaminhar automaticamente para Próxima, sem tocar a música atual.
S.requests.push({id:'r3',name:'Canção manual',group:'Louvor',videoId:'REQ00000003',lyrics:'❌ Letra não encontrada no catálogo.'});
S.next=null;await page.click('#t-live');await liveTab('requests');await page.evaluate(()=>pollLive());await page.waitForFunction(()=>document.getElementById('reqhead').textContent.includes('(1)'));
const pasteRequestRow=page.locator('#reqlist .item').filter({hasText:'Canção manual'});
await pasteRequestRow.locator('button').filter({hasText:'Buscar letra'}).click();
await pasteRequestRow.locator('[data-role="track"]').fill('Canção manual');
await pasteRequestRow.locator('[data-role="artist"]').fill('Grupo Louvor');
const requestLyricsText='Primeira estrofe completa\nmais uma linha\n\nRefrão completo\nsegunda linha do refrão';
await pasteRequestRow.locator('[data-role="lyrics"]').fill(requestLyricsText);
await pasteRequestRow.locator('button').filter({hasText:'Salvar e enviar para Próxima'}).click();
await page.waitForFunction(()=>document.getElementById('live-next').style.display==='block');
ok(lastCall('reqlyricspaste')!==undefined&&JSON.parse(lastCall('reqlyricspaste')[1]).text===requestLyricsText,'letra colada no pedido é enviada completa, preservando as quebras de estrofe');
ok(S.next&&S.next.videoId==='REQ00000003','após salvar, o pedido vira Próxima quando a posição está livre');
ok((await text('st')).includes('Próxima música preparada')||await page.evaluate(()=>document.getElementById('live-next').style.display==='block'),'controle encaminha para a área Próxima sem iniciar a reprodução');
ok(remoteCommandSource.includes('case "reqlyricssearch"')&&remoteCommandSource.includes('case "reqlyricspaste"')&&remoteCommandSource.includes('case "reqlyricsuse"'),'comandos de busca, colagem e seleção estão roteados no servidor');
ok(remoteRequestsSource.includes('SaveRequestPlainLyrics')&&remoteRequestsSource.includes('SearchRequestLyricsAsync')&&remoteRequestsSource.includes('PrepareRequestLyricsAsNextIfAvailable'),'controle reutiliza o fluxo de Pedidos do computador e prepara a próxima sem trocar uma próxima ocupada');

// 13) O painel remoto de sincronização exibe candidato e preserva bloqueio de projeção.
ok(page_html.includes('id="remoteSyncState"') && page_html.includes("act('syncstatus')"), 'controle remoto contém o painel de sincronização e consulta o estado do desktop');
ok(page_html.includes("function renderRemoteSyncStatus(s)") && page_html.includes("candidate_review") && page_html.includes("Candidato pronto para revisão humana"), 'painel mobile apresenta candidato para revisão humana');
const candidateUi=await page.evaluate(()=>{renderRemoteSyncStatus({Stage:'candidate_review',OverallProgress:100,StatusCode:'candidate_requires_human_review',CanProject:false,IsCandidateForReview:true,PlaybackId:'playback-ui-14g'});return document.getElementById('remoteSyncState').textContent;});
ok(candidateUi.includes('revisão humana')&&candidateUi.includes('playback-ui-14g')&&candidateUi.includes('projeção bloqueada'), 'candidato móvel mostra playback e mantém projeção bloqueada');
const readyUi=await page.evaluate(()=>{renderRemoteSyncStatus({Stage:'ready',OverallProgress:100,StatusCode:'validated',CanProject:true});return document.getElementById('remoteSyncState').textContent;});
ok(readyUi.includes('pronta para projeção validada'), 'Ready legado mantém a mensagem de projeção validada');

// 13) A aba de sincronização remota consulta e renderiza o estado do motor desktop.
ok(page_html.includes('id="t-ai"') && page_html.includes('id="p-ai"') && page_html.includes("refreshRemoteSyncStatus()"), 'controle remoto contém a aba e a consulta de sincronização');
await page.click('#t-ai');
await page.waitForFunction(()=>document.getElementById('p-ai').style.display==='block');
await page.click('#p-ai button'); await page.waitForTimeout(250);
ok(lastCall('syncstatus')!==undefined, 'aba de sincronização móvel envia syncstatus ao computador');
const refreshedUi=await page.locator('#remoteSyncState').textContent();
ok(refreshedUi.includes('Aguardando')||refreshedUi.includes('Etapa:'), 'refresh mostra o estado recebido do motor desktop');
await page.click('#t-live');

// 14) PIN trocado no computador: volta a pedir
S.pin='7777'; await page.evaluate(()=>tab('live')); await page.waitForFunction(()=>document.getElementById('pinbox').style.display==='block',null,{timeout:6000});
ok(true,'PIN trocado: celular volta a pedir o PIN');
await page.screenshot({path:'/tmp/shot_phone_pin.png'});
ok(errors.length===0,'sem erros de JavaScript: '+errors.join('|'));

// captura bonita da aba ao vivo (estado de exemplo)
S.pin='1234'; S.now={title:'Grande é o Senhor — Adhemar',state:'tocando',line:'Grande é o Senhor\ne digno de louvor',nextLine:'Na cidade do nosso Deus'};
S.next=mkNext('FOREIGN00001','Santo — Fernandinho','needsreview');
S.next.headline='⚠ NEEDS REVIEW: a sincronização de outra gravação não comprova a mesma gravação. Nenhum cue será aplicado automaticamente.';
S.next.warning='NeedsReview: origem sem VideoId exato';
S.checkingUntil=0;
S.requests=[{id:'r9',name:'Reconstrução',group:'Jovens',lyrics:'⚠ NEEDS REVIEW: origem sem VideoId exato; não aplicada automaticamente.'}];
await page.evaluate(()=>{localStorage.setItem('lyra-pin','1234');}); await page.goto(base); await page.click('#t-live'); await page.waitForSelector('#app',{state:'visible'});
await page.waitForFunction(()=>document.getElementById('nstatus').textContent.includes('NEEDS REVIEW'));
ok((await text('nstatus')).includes('NEEDS REVIEW'),'Ao Vivo remoto mostra NeedsReview para origem sem VideoId exato');
ok((await text('playbtn')).includes('sem letra automática'),'controle remoto não anuncia projeção automática para candidata NeedsReview');
await liveTab('requests');
await page.waitForFunction(()=>document.getElementById('reqlist').textContent.includes('NEEDS REVIEW'));
ok((await text('reqlist')).includes('NEEDS REVIEW'),'Pedidos remoto mantém visível o aviso NeedsReview');
S.next=mkNext('EXACT000001','Santo — Fernandinho','synced'); S.next.autoSync=true; S.checkingUntil=0; S.requests=[];
await page.goto(base); await page.click('#t-live'); await page.waitForSelector('#app',{state:'visible'});
await page.waitForFunction(()=>document.getElementById('nstatus').textContent.includes('Sincronização salva pronta'),null,{timeout:6000});
await page.waitForFunction(()=>document.getElementById('confirmbox').style.display==='none');
ok((await text('nstatus')).includes('Sincronização salva pronta'),'controle remoto indica sincronização de identidade exata pronta');
ok(await page.locator('#confirmbox').evaluate(el=>getComputedStyle(el).display==='none'),'controle remoto não pede confirmação novamente para identidade exata');
S.next=mkNext('REQ00000009','Santo — Fernandinho','synced'); S.checkingUntil=0; S.requests=[{id:'r9',name:'Reconstrução',group:'Jovens',lyrics:'🟡 Letra só em texto (sem tempos)'}];
await page.goto(base); await page.click('#t-live'); await page.waitForSelector('#confirmbox',{state:'visible'});
await page.waitForTimeout(500); await page.screenshot({path:'/tmp/shot_phone_live.png',fullPage:true});
await browser.close(); server.close();
console.log(`celular: ${pass} ok, ${fail} falhas`); process.exit(fail?1:0);
