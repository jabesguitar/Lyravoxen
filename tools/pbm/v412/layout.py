"""Apply only to the assembled V388 desktop, after all previous overlays."""
import sys
from pathlib import Path
from xml.dom import minidom
root=Path(sys.argv[1])
p=root/'MainWindow.xaml'
doc=minidom.parse(str(p))
def one(items):
    (x,)=items
    return x
def named(key):return one(x for x in doc.getElementsByTagName('*') if x.getAttribute('x:Name')==key)
def attrs(node,**kw):
    for k,v in kw.items():node.setAttribute(k,v)
    return node
def add(parent,tag,**kw):
    node=attrs(doc.createElement(tag),**kw)
    parent.appendChild(node)
    return node
player=named('YoutubePlayer')
border=player.parentNode.parentNode
host=border.parentNode
assert host.localName=='Grid' and border.localName=='Border'
# Wrap the original left panel, preserving both bottom cells of the live grid.
wrapper=doc.createElement('Grid')
host.replaceChild(wrapper,border)
defs=add(wrapper,'Grid.ColumnDefinitions')
add(defs,'ColumnDefinition',Width='*')
add(defs,'ColumnDefinition',Width='106')
wrapper.appendChild(border)
attrs(border,Padding='3',CornerRadius='9',Background='{DynamicResource Panel}')
for x in player.parentNode.getElementsByTagName('TextBlock'):
    if 'YOUTUBE' in x.getAttribute('Text').upper():attrs(x,Margin='4,2',FontSize='11',Foreground='{DynamicResource Accent}')
frame=add(wrapper,'Border',Background='{DynamicResource Panel}',CornerRadius='9',Padding='4',Margin='2,3',**{'Grid.Column':'1'})
strip=add(add(frame,'ScrollViewer',VerticalScrollBarVisibility='Auto',HorizontalScrollBarVisibility='Disabled'),'StackPanel')
for key,label in [('LineCountBox','Linhas'),('MusicComposerBox','Autor'),('MusicArtistBox','Artista')]:
    box=named(key)
    prev=box.previousSibling
    while prev and prev.nodeType!=1:prev=prev.previousSibling
    if prev and prev.localName=='TextBlock' and prev.getAttribute('Text') in ('INTÉRPRETE','LINHAS NA PROJEÇÃO'):
        prev.parentNode.removeChild(prev)
    add(strip,'TextBlock',Text=label,Foreground='{DynamicResource Accent}',FontWeight='SemiBold',FontSize='11',Margin='3,4,0,1')
    strip.appendChild(box)
    attrs(box,Width='Auto',Height='29',MinHeight='26',Margin='1',FontSize='12',Padding='4,2',Visibility='Visible',IsTabStop='True',**{'AutomationProperties.AutomationId':key,'AutomationProperties.Name':label})
nextInfo=named('NextTrackText')
button=add(nextInfo.parentNode,'Button',Content='Selecionar e copiar dados',Click='CopyNext412',Height='24',MinHeight='22',Padding='3,1',Margin='1',FontSize='10',**{'AutomationProperties.AutomationId':'CopyNext412'})
nextInfo.parentNode.insertBefore(button,nextInfo.nextSibling)
p.write_bytes(doc.toxml(encoding='utf-8'))
p=root/'MainWindow.Requests.cs'
s=p.read_text(encoding='utf-8-sig')
def edit(a,b):
    global s
    assert s.count(a)==1,a
    s=s.replace(a,b)
edit('int cols = w >= 840 ? 2 : 1;', 'int cols = w >= 825 ? 3 : 2;')
edit('Math.Abs(cardsGrid.ItemWidth - tile) > 1','Math.Abs(cardsGrid.ItemWidth - tile) >= 1')
edit('card.Margin = new Thickness(4, 7, 4, 7);','card.Margin = new Thickness(3);')
a=s.index('    private System.Windows.Controls.Border BuildRequestCard')
b=s.index('return card;',a)
block=s[a:b]
edit(block,block.replace('Thickness(15)','Thickness(7)').replace('Thickness(0, 7, 0, 7)','Thickness(3)').replace('Thickness(8)','Thickness(3)').replace('TextWrapping = TextWrapping.Wrap,','TextWrapping = TextWrapping.NoWrap,').replace('var item = request;', 'var item = request;').replace('content.Children.Add(buttons);','''foreach(var control412 in buttons.Children.OfType<System.Windows.Controls.Button>()){
                        control412.MinHeight=27;control412.Padding=new Thickness(5,2,5,2);
                        control412.Margin=new Thickness(1);control412.FontSize=11;
                    }
                    content.Children.Add(buttons);'''))
assert 'Baixar offline' in s and 'ImportOfflineForRequest(item)' in s
p.write_text(s,encoding='utf8')
(root/'MainWindow.Copy412.cs').write_text('''namespace Lyravoxen;
public partial class MainWindow
{
    private void CopyNext412(object sender,System.Windows.RoutedEventArgs e){
        var url=_nextVideoUrl??_nextOfflineVideo?.Url??"";
        var id=YouTubeLink.TryGetVideoId(url);
        var song=_nextOfflineVideo??(string.IsNullOrWhiteSpace(id)?null:
            _library.SelectMany(f=>f.Videos).FirstOrDefault(x=>x.VideoId==id)??_permanentLyrics?.Find(id,url));
        var panel=new System.Windows.Controls.StackPanel{Margin=new System.Windows.Thickness(14)};
        void Field(string label,string? value){
            if(string.IsNullOrWhiteSpace(value))return;
            panel.Children.Add(new System.Windows.Controls.TextBlock{Text=label,Margin=new System.Windows.Thickness(2,5,0,2)});
            var box=new System.Windows.Controls.TextBox{Text=value,IsReadOnly=true,TextWrapping=System.Windows.TextWrapping.Wrap,
                MaxHeight=85,VerticalScrollBarVisibility=System.Windows.Controls.ScrollBarVisibility.Auto};
            box.GotKeyboardFocus+=(_,_)=>box.SelectAll();
            panel.Children.Add(box);
        }
        Field("Título",song?.TrackName);Field("Artista",song?.Artist);
        Field("Link",url);Field("Próxima música",NextTrackText.Text);Field("Letra",NextLyricsText.Text);
        new System.Windows.Window{Owner=this,Content=panel,Width=460,SizeToContent=System.Windows.SizeToContent.Height,
            WindowStartupLocation=System.Windows.WindowStartupLocation.CenterOwner,Title="Selecionar e copiar • Ctrl+C"}.ShowDialog();
    }
}
'''.replace('namespace Lyravoxen;', 'using Lyravoxen.Services;using Lyravoxen.Models;using Lyravoxen.Integration;\\nnamespace Lyravoxen;'),encoding='utf8')
