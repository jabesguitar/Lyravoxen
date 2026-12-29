using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Wpf=System.Windows;
using TextBlock=System.Windows.Controls.TextBlock;

namespace Lyravoxen;

/// <summary>Fit the current lyric inside its existing visual container, without
/// changing the card, text, projection clock, or panel geometry.</summary>
internal static class LyricTextFit
{
    internal static void Attach(TextBlock display,Func<double> maximum)
    {
        string? previousText=null;
        double previousWidth=-1,previousHeight=-1,previousCap=-1,previousFit=0;
        display.LayoutUpdated+=(_,_)=>{
            if(!display.IsVisible||display.Parent is not Wpf.FrameworkElement area)return;
            double width=area.ActualWidth-display.Margin.Left-display.Margin.Right-4;
            double height=area.ActualHeight-display.Margin.Top-display.Margin.Bottom-4;
            if(width<=0||height<=0)return;
            double cap=maximum();
            string text=display.Text??"";
            if(text!=previousText||Math.Abs(width-previousWidth)>.25||
               Math.Abs(height-previousHeight)>.25||Math.Abs(cap-previousCap)>.01){
                previousText=text;previousWidth=width;previousHeight=height;previousCap=cap;
                previousFit=FindFit(display,text,width,height,cap);
            }
            if(previousFit>0&&Math.Abs(display.FontSize-previousFit)>.01)display.FontSize=previousFit;
        };
    }
    private static double FindFit(TextBlock source,string text,double width,double height,double cap)
    {
        if(string.IsNullOrWhiteSpace(text))return cap;
        var probe=new TextBlock{Text=text,FontFamily=source.FontFamily,FontWeight=source.FontWeight,
            FontStyle=source.FontStyle,FontStretch=source.FontStretch,TextWrapping=source.TextWrapping,
            TextAlignment=source.TextAlignment,LineHeight=source.LineHeight,LineStackingStrategy=source.LineStackingStrategy,
            FlowDirection=source.FlowDirection,Padding=source.Padding};
        bool Fits(double size){
            probe.FontSize=size;
            probe.Measure(new Wpf.Size(width,double.PositiveInfinity));
            return probe.DesiredSize.Height<=height&&probe.DesiredSize.Width<=width+.5;
        }
        if(Fits(cap))return cap;
        double low=Math.Min(8,cap),high=cap;
        if(!Fits(low))return low; // pathological text remains intact, never silently truncated
        for(int i=0;i<12;i++){
            double mid=(low+high)/2;
            if(Fits(mid))low=mid;else high=mid;
        }
        return Math.Floor(low*4)/4;
    }
}
