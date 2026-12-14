"""Confere se cada botão do XAML (e das janelas criadas em C#) é citado na Ajuda (MainWindow.Help.cs).
Rode depois de criar uma função nova:  python3 tests/help_coverage.py   -> lista o que falta explicar na Ajuda."""
import re,os,sys,unicodedata
D=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','src','Lyravoxen.Desktop')
def norm(t):
    t=unicodedata.normalize('NFD',t); t=''.join(c for c in t if unicodedata.category(c)!='Mn')
    return re.sub(r'[^a-z0-9]+',' ',t.lower()).strip()
help_text=norm(open(os.path.join(D,'MainWindow.Help.cs'),encoding='utf-8').read())
help_source=open(os.path.join(D,'MainWindow.Help.cs'),encoding='utf-8').read()
remote_source=open(os.path.join(D,'Services','RemoteControlServer.cs'),encoding='utf-8').read()
sources=[open(os.path.join(D,f),encoding='utf-8').read() for f in ['MainWindow.xaml']+[f for f in os.listdir(D) if f.startswith('MainWindow.') and f.endswith('.cs') and f!='MainWindow.Help.cs']]
labels=set()
for src in sources:
    labels|=set(re.findall(r'<Button[^>]*\bContent="([^"]{4,})"',src))
    labels|=set(re.findall(r'(?:RequestButton|Button\s*\{\s*Content\s*=)\(?\s*"([^"]{4,})"',src))
ignore={'Fechar','Salvar','Importar','Abrir','Cancelar','Testar conexão','Nova senha','Copiar senha'}
missing=[]
if 'if (ReferenceEquals(tab, AiWorkspaceTab)) return AiHelp;' not in help_source:
    missing.append('Assistente IA: aba deve abrir sua página de Ajuda específica')
if 'if (ReferenceEquals(tab, NextMusicTab))' not in help_source:
    missing.append('Próxima música: ajuda contextual deve usar a identidade da aba')
for required in ('IA musical — botão circular', 'Sincronizar música atual',
                 'Configuração e teste do Gemini', 'Estado e segurança da sincronização',
                 'Pesquisar na ajuda', 'No celular, a página IA'):
    if norm(required) not in help_text:
        missing.append('Ajuda: falta documentar ' + required)
for required in ('Pesquisa geral', 'Endereço / Ir', 'Voltar', 'Avançar', 'Atualizar', 'NeedsReview / Validated'):
    if norm(required) not in help_text:
        missing.append('Assistente IA: falta documentar ' + required)
if 'Assistente IA e navegação geral' not in remote_source:
    missing.append('Controle remoto: falta documentar a navegação geral do Assistente IA')
for label in sorted(labels):
    n=norm(label)
    if len(n)<4 or label in ignore or re.search(r'\(\d+\)$',label): continue  # rótulos com contador, ex.: Pedidos (0)
    if n not in help_text: missing.append(label)
# Permanent delivery contract: local help and phone help/state must stay in parity.
for required in ('Importar edição bíblica autorizada', 'TELÃO PRÓPRIO', 'Selecionar versão', 'envio'):
    if norm(required) not in help_text:
        missing.append('Protocolo Ajuda/Controle: falta ' + required)
for required in ('Bíblia e versões', 'remoteBibleSource', 'remoteBibleOutput', 'biblestate', 'biblesource', 'Selecionar versão'):
    if required not in remote_source:
        missing.append('Protocolo Ajuda/Controle remoto: falta ' + required)
print('Botões sem menção na Ajuda:' if missing else 'Ajuda cobre todos os botões.')
for m in missing: print('  -',m)
sys.exit(1 if missing else 0)
