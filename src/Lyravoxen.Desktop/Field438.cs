using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Lyravoxen;

internal static class Field438
{
    private static string Key(string? s) =>
        Regex.Replace((s??"").Normalize().ToUpperInvariant(),@"[^\p{L}\p{N}]+"," ").Trim();

    // Private review decisions are scoped to the exact video and normalized text.
    // Validate the file once per run. Do not log the text or the decision list.
    private static readonly Lazy<HashSet<string>> Decisions=new(()=>{
        var path=System.IO.Path.Combine(AppContext.BaseDirectory,"review438.txt");
        if(!System.IO.File.Exists(path))return new HashSet<string>();
        return System.IO.File.ReadLines(path).Select(x=>x.Trim())
            .Where(x=>Regex.IsMatch(x,@"^[A-Za-z0-9_-]{11} [A-F0-9]{64}$")).ToHashSet();
    });
    internal static bool Rejected(string? id,string? text)
    {
        if(string.IsNullOrWhiteSpace(id)||string.IsNullOrWhiteSpace(text)||Decisions.Value.Count==0)return false;
        var bytes=System.Text.Encoding.UTF8.GetBytes(text.Replace("\r","").Trim());
        return Decisions.Value.Contains(id+" "+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)));
    }

    // Never use another recording's clock. Require full agreement, including repeated lines.
    internal static string? Local(string? title,string? artist,
        IEnumerable<(string? title,string? artist,string? text)> sources)
    {
        var track=Key(title); var name=Key(artist);
        if(track.Length<4 || name.Length<3 || Regex.IsMatch(track,@"\b(MEDLEY|POT POURRI|MASHUP)\b"))return null;
        string? first=null,signature=null;
        foreach(var row in sources){
            if(Key(row.title)!=track || Key(row.artist)!=name || string.IsNullOrWhiteSpace(row.text))continue;
            if(row.text.Length>80000)return null;
            var lines=row.text.Split('\n').Select(Key).Where(x=>x.Length>0).ToArray();
            if(lines.Distinct().Count()<3)return null;
            var key=string.Join("\n",lines);
            if(signature!=null && signature!=key)return null;
            signature=key;first??=row.text.Trim();
        }
        return first;
    }

    // Flag clear contradictions only. A short excerpt or a silent intro is inconclusive.
    internal static bool Conflict(string? lyrics,IEnumerable<string?> cueText)
    {
        if(string.IsNullOrWhiteSpace(lyrics)||lyrics.Length>80000)return false;
        static HashSet<string> Terms(string? s)=>Key(s).Split(' ').Where(x=>x.Length>=4).ToHashSet();
        var a=Terms(lyrics);var b=Terms(string.Join("\n",cueText.Take(400)));
        var n=Math.Min(a.Count,b.Count);
        return n>=12 && a.Intersect(b).Count()*10<n;
    }

    internal sealed record CardMatch(int FirstCard,int LastCard,int FirstLine,int LineCount,double Confidence);

    private static string N(string? value){
        var decomposed=(value??"").Normalize(NormalizationForm.FormD);
        var plain=new string(decomposed.Where(c=>CharUnicodeInfo.GetUnicodeCategory(c)!=UnicodeCategory.NonSpacingMark).ToArray());
        return Regex.Replace(plain.ToUpperInvariant(),@"[^\p{L}\p{N}]+"," ").Trim();
    }
    private static string[] Words(string value)=>N(value).Split(' ',StringSplitOptions.RemoveEmptyEntries);

    // Generic video/playback splash cards. A card is metadata only when every word is
    // boilerplate or a short connector and at least one strong video label is present.
    // Lyric content that merely mentions one of these words is left for matching.
    private static readonly HashSet<string> SplashStrong=new(StringComparer.Ordinal){
        "PLAYBACK","PLAYBACKS","KARAOKE","INSTRUMENTAL","INSTRUMENTAIS",
        "LEGENDADO","LEGENDADA","LEGENDADOS","LEGENDADAS","LYRIC","LYRICS",
        "INSCREVA","INSCREVASE","YOUTUBE"
    };
    private static readonly HashSet<string> SplashWords=new(StringComparer.Ordinal){
        "PLAYBACK","PLAYBACKS","OFICIAL","OFICIAIS","LEGENDADO","LEGENDADA","LEGENDADOS","LEGENDADAS",
        "LETRA","LETRAS","KARAOKE","INSTRUMENTAL","INSTRUMENTAIS","INSCREVA","INSCREVASE",
        "LYRIC","LYRICS","VIDEO","VIDEOS","CLIPE","CLIPES","AUDIO","YOUTUBE","COMPARTILHAR"
    };
    private static readonly HashSet<string> SplashConnectors=new(StringComparer.Ordinal){
        "COM","DE","DO","DA","DOS","DAS","E","SE","NO","NA","EM","PARA","PRA","O","A","OS","AS"
    };
    private static bool PlaybackSplash(string card){
        var words=Words(card);
        if(words.Length==0 || words.Length>12)return false;
        var strong=words.Any(SplashStrong.Contains) ||
            (words.Contains("COM") && words.Any(w=>w is "LETRA" or "LETRAS"));
        if(!strong)return false;
        return words.All(w=>SplashWords.Contains(w) || SplashConnectors.Contains(w));
    }

    // P31 candidate B: core of a card after also dropping one trailing edge line of at most
    // two words, when the remaining lines still hold at least four words. Used only to
    // recognise a continuation of the immediately preceding matched observation.
    private static string? ShortTrailingCore(string? raw){
        var source=(raw??"").Replace("\r\n","\n").Replace('\r','\n');
        var lines=source.Split('\n').Select(x=>x.Trim()).Where(x=>x.Length>0).ToList();
        if(lines.Count<2)return null;
        var last=lines[^1];
        var lastWords=Words(last).Length;
        if(lastWords==0 || lastWords>2)return null;
        var rest=lines.Take(lines.Count-1).ToList();
        if(rest.Sum(x=>Words(x).Length)<4)return null;
        return N(WithoutParentheticals(PrepareCard(string.Join("\n",rest))));
    }
    // Drop isolated 1-2 character edge lines (watermark / clipped border) from a
    // multi-line card when the remaining text still has at least four words.
    private static string PrepareCard(string? raw){
        var source=(raw??"").Replace("\r\n","\n").Replace('\r','\n');
        var lines=source.Split('\n').Select(x=>x.Trim()).Where(x=>x.Length>0).ToList();
        static bool Stray(string line){
            var key=N(line);
            if(key.Length==0)return true;
            return !key.Contains(' ') && key.Length<=2;
        }
        static int WordCount(IEnumerable<string> part)=>part.Sum(x=>Words(x).Length);
        while(lines.Count>1 && Stray(lines[0]) && WordCount(lines.Skip(1))>=4)
            lines.RemoveAt(0);
        while(lines.Count>1 && Stray(lines[^1]) && WordCount(lines.Take(lines.Count-1))>=4)
            lines.RemoveAt(lines.Count-1);
        // V438-P15: drop generic player-chrome lines (a bare clock, the "Mais vídeos" shelf label,
        // or a bare www address) from a multi-line card, wherever they sit, when the remaining
        // text still has at least four words. Never empties a card; single-line cards untouched.
        if(lines.Count>1){
            var kept=lines.Where(x=>!PlayerChromeLine(x)).ToList();
            if(kept.Count>0 && kept.Count<lines.Count && WordCount(kept)>=4)
                lines=kept;
        }
        return string.Join(" ",lines);
    }

    private static readonly Regex ClockLine=new(@"^\d{1,2}\s*:\s*\d{2}(\s*[/|]\s*\d{1,2}\s*:\s*\d{2})?\s*[.,]?$",RegexOptions.CultureInvariant);
    private static bool PlayerChromeLine(string line){
        var trimmed=line.Trim().Trim('|').Trim();
        if(ClockLine.IsMatch(trimmed))return true;
        var words=Words(trimmed);
        if(words.Length==2 && words[0]=="MAIS" && words[1]=="VIDEOS")return true;
        if(words.Length>=3 && words[0]=="WWW" && words[^1]=="COM")return true;
        return false;
    }

    // V438-P15: closed parenthetical annotations, e.g. "(2x)", "(4x)" or a backing ad-lib such as
    // "(sabe o que acontece?)", are not part of the sung line. They are removed for comparison only
    // when the text outside the parentheses still contains at least one letter or digit; a text that
    // is entirely parenthetical (for example a splash title) is kept exactly as before.
    private static readonly Regex ClosedParenthetical=new(@"\([^()]*\)",RegexOptions.CultureInvariant);
    private static string WithoutParentheticals(string? text){
        var source=text??"";
        if(!source.Contains('(') || !source.Contains(')'))return source;
        var stripped=ClosedParenthetical.Replace(source," ");
        return N(stripped).Length==0?source:stripped;
    }

    private static int CharDistance(string a,string b){
        var prev=Enumerable.Range(0,b.Length+1).ToArray();
        var next=new int[b.Length+1];
        for(var i=1;i<=a.Length;i++){
            next[0]=i;
            for(var j=1;j<=b.Length;j++)
                next[j]=Math.Min(Math.Min(next[j-1]+1,prev[j]+1),prev[j-1]+(a[i-1]==b[j-1]?0:1));
            (prev,next)=(next,prev);
        }
        return prev[b.Length];
    }

    // Exact words cost 0. A clipped or one-character OCR error on a longer word
    // costs a fraction. Short words and unrelated words stay a full mismatch.
    private static double WordCost(string a,string b){
        if(a==b)return 0;
        var max=Math.Max(a.Length,b.Length);
        var min=Math.Min(a.Length,b.Length);
        if(min<4)return 1;
        var d=CharDistance(a,b);
        if(d==1 && max>=5)return 0.20;
        if(d==2 && max>=7 && (double)d/max<=0.30)return 0.40;
        return 1;
    }

    private static double Similarity(string[] a,string[] b){
        if(a.Length==0||b.Length==0)return 0;
        var prev=Enumerable.Range(0,b.Length+1).Select(x=>(double)x).ToArray();
        var next=new double[b.Length+1];
        for(var i=1;i<=a.Length;i++){
            next[0]=i;
            for(var j=1;j<=b.Length;j++)
                next[j]=Math.Min(Math.Min(next[j-1]+1,prev[j]+1),prev[j-1]+WordCost(a[i-1],b[j-1]));
            (prev,next)=(next,prev);
        }
        return 1.0-prev[b.Length]/Math.Max(a.Length,b.Length);
    }

    private sealed record CardRun(bool InputRejected,CardMatch[] Matches,int Covered,CardDiagnosis[] Rows);

    // Shared ordered matcher. MatchCards and DiagnoseCards both read this result,
    // so the shadow labels cannot drift from the association.
    private static CardRun Evaluate(string[] lines,string[] cards,string? title,string? artist,double minimumConfidence,
        double[]? cardTimes)
    {
        var noneM=Array.Empty<CardMatch>();
        var noneD=Array.Empty<CardDiagnosis>();
        if(lines.Length is <2 or >300 || cards.Length is <2 or >300 ||
           !double.IsFinite(minimumConfidence) || minimumConfidence is <0 or >1)
            return new CardRun(true,noneM,0,noneD);
        var expected=lines.Select(l=>N(WithoutParentheticals(l))).ToArray();
        var seen=cards.Select(c=>N(WithoutParentheticals(PrepareCard(c)))).ToArray();
        if(expected.Any(string.IsNullOrEmpty)||seen.Any(string.IsNullOrEmpty))
            return new CardRun(true,noneM,0,noneD);
        var titleKey=N(title);var artistKey=N(artist);
        bool Metadata(string card)=>card.Length>0 &&
            (card==titleKey || card==artistKey ||
             (titleKey.Length>0 && artistKey.Length>0 && card==artistKey+" "+titleKey) ||
             PlaybackSplash(card));
        var matches=new List<CardMatch>();
        var rows=new List<CardDiagnosis>();
        // V438-P5: top-scoring occurrences of each card left ambiguous in pass 1.
        var repeats=new Dictionary<int,(int start,int end,double score)[]>();
        var covered=0;var nextLine=0;var previousCard=-1;var previousText="";var lastMatchedCard=-1;
        for(var cardIndex=0;cardIndex<seen.Length;cardIndex++){
            var card=seen[cardIndex];
            if(card==previousText && previousCard==cardIndex-1){
                if(matches.Count>0 && lastMatchedCard==previousCard){
                    matches[^1]=matches[^1] with {LastCard=cardIndex};
                    rows.Add(new CardDiagnosis(cardIndex,"repeat_observation",1,-1,0));
                    lastMatchedCard=cardIndex;
                }else rows.Add(new CardDiagnosis(cardIndex,"repeat_observation",0,-1,0));
                previousCard=cardIndex;
                continue;
            }
            previousText=card;previousCard=cardIndex;
            if(matches.Count==0 && Metadata(card)){
                rows.Add(new CardDiagnosis(cardIndex,"metadata",0,-1,0));
                continue;
            }
            var cardWords=Words(card);
            if(cardWords.Length<4){
                rows.Add(new CardDiagnosis(cardIndex,"short_card",0,-1,0));
                continue;
            }
            var candidates=new List<(int start,int end,double score)>();
            var bestAny=0.0;
            for(var start=nextLine;start<expected.Length;start++){
                for(var end=start+1;end<=Math.Min(expected.Length,start+12);end++){
                    var phrase=Words(string.Join(" ",expected.Skip(start).Take(end-start)));
                    var score=Similarity(phrase,cardWords);
                    if(score>bestAny)bestAny=score;
                    if(score>=minimumConfidence)candidates.Add((start,end,score));
                }
            }
            if(candidates.Count==0){
                rows.Add(new CardDiagnosis(cardIndex,"below_confidence",bestAny,-1,0));
                continue;
            }
            var best=candidates.Max(x=>x.score);
            var top=candidates.Where(x=>best-x.score<=.015).ToArray();
            // A repeated lyric can be visually identical at several positions.
            // Leave that card unmatched until later ordered evidence disambiguates it.
            if(top.Select(x=>x.start).Distinct().Count()>1){
                rows.Add(new CardDiagnosis(cardIndex,"ambiguous_repeat",best,-1,0));
                repeats[cardIndex]=top;
                continue;
            }
            var selected=top.OrderByDescending(x=>x.end-x.start).First();
            matches.Add(new CardMatch(cardIndex,cardIndex,selected.start,selected.end-selected.start,selected.score));
            rows.Add(new CardDiagnosis(cardIndex,"matched",selected.score,selected.start,selected.end-selected.start));
            covered+=selected.end-selected.start;
            lastMatchedCard=cardIndex;
            nextLine=selected.end;
        }
        if(repeats.Count>0)
            DisambiguateByAnchors(matches,rows,repeats,seen,ref covered);
        // V438-P12 pass 2B only runs when the caller supplies one visible-card time per card.
        if(repeats.Count>0 && cardTimes!=null && cardTimes.Length==cards.Length)
            DisambiguateByTime(matches,rows,repeats,seen,cardTimes,ref covered);
        // V438-P13 pass 2C: monotonic arc consistency across consecutive ambiguous_repeat cards.
        // When it confirms new anchors, one clean follow-up of pass 2 and pass 2B re-evaluates
        // cards now sandwiched between confirmed anchors under the same strict rules.
        if(repeats.Count>0 && DisambiguateByMonotonicOrder(matches,rows,repeats,seen,expected.Length,ref covered)>0){
            DisambiguateByAnchors(matches,rows,repeats,seen,ref covered);
            if(repeats.Count>0 && cardTimes!=null && cardTimes.Length==cards.Length)
                DisambiguateByTime(matches,rows,repeats,seen,cardTimes,ref covered);
        }
        // P31 candidate B post-pass: a below_confidence card that continues the immediately
        // preceding matched observation, differing only by one short trailing line (at most two
        // words), is recorded as repeat_observation of that match. It never creates a new match,
        // never changes covered lines, and never runs on a card that matched on its own.
        if(matches.Count>0){
            for(var cardIndex=1;cardIndex<seen.Length;cardIndex++){
                var rowIndex=rows.FindIndex(r=>r.Card==cardIndex);
                if(rowIndex<0 || rows[rowIndex].Outcome!="below_confidence")continue;
                var prev=cardIndex-1;
                var host=matches.FindIndex(m=>prev>=m.FirstCard && prev<=m.LastCard);
                if(host<0)continue;
                var anchorText=seen[matches[host].FirstCard];
                var core=seen[cardIndex]==anchorText ? seen[cardIndex] : ShortTrailingCore(cards[cardIndex]);
                if(core==null || core!=anchorText)continue;
                rows[rowIndex]=new CardDiagnosis(cardIndex,"repeat_observation",1,-1,0);
                if(cardIndex>matches[host].LastCard)
                    matches[host]=matches[host] with {LastCard=cardIndex};
            }
        }
        return new CardRun(false,matches.ToArray(),covered,rows.ToArray());
    }

    // V438-P5 pass 2: anchor-bounded disambiguation of repeated cards.
    // An ambiguous_repeat card is resolved only when confirmed anchors bound it and
    // exactly one of its top-scoring occurrences fits inside that anchor window:
    //   sandwiched: prevEnd <= start and end <= nextStart
    //   trailing:   prevEnd <= start
    //   leading:    end <= nextStart
    // Zero or two-or-more fitting occurrences stay ambiguous_repeat. Resolved cards
    // become anchors for the next round, and every accepted resolution must keep the
    // whole card sequence strictly ordered and non-overlapping. Generic: no song,
    // artist or VideoId is referenced.
    private static void DisambiguateByAnchors(List<CardMatch> matches,List<CardDiagnosis> rows,
        Dictionary<int,(int start,int end,double score)[]> repeats,string[] seen,ref int covered)
    {
        var anchors=new SortedDictionary<int,(int start,int end)>();
        foreach(var m in matches)anchors[m.FirstCard]=(m.FirstLine,m.FirstLine+m.LineCount);
        var pending=new SortedSet<int>(repeats.Keys);
        while(pending.Count>0 && anchors.Count>0){
            var proposals=new List<(int card,int start,int end,double score)>();
            foreach(var card in pending){
                // V438-P13: a follow-up run must never re-propose a card already resolved by pass 2B/2C.
                var pendingIndex=rows.FindIndex(r=>r.Card==card);
                if(pendingIndex<0 || rows[pendingIndex].Outcome!="ambiguous_repeat"){continue;}
                int? prevEnd=null,nextStart=null;
                foreach(var a in anchors){
                    if(a.Key<card)prevEnd=a.Value.end;
                    else if(a.Key>card){nextStart=a.Value.start;break;}
                }
                if(prevEnd==null && nextStart==null)continue;
                var fitting=repeats[card].Where(c=>
                    (prevEnd==null || c.start>=prevEnd.Value) &&
                    (nextStart==null || c.end<=nextStart.Value)).ToArray();
                var starts=fitting.Select(c=>c.start).Distinct().ToArray();
                if(starts.Length!=1)continue;
                var chosen=fitting.Where(c=>c.start==starts[0])
                    .OrderByDescending(c=>c.score).ThenByDescending(c=>c.end-c.start).First();
                proposals.Add((card,chosen.start,chosen.end,chosen.score));
            }
            if(proposals.Count==0)break;
            // Validate anchors plus proposals in card order; a proposal that breaks
            // order or overlaps a neighbour is dropped, and if two proposals conflict
            // with each other both are dropped instead of guessing.
            var dropped=new HashSet<int>();
            while(true){
                var sequence=anchors.Select(a=>(card:a.Key,start:a.Value.start,end:a.Value.end,proposal:false))
                    .Concat(proposals.Where(p=>!dropped.Contains(p.card)).Select(p=>(card:p.card,start:p.start,end:p.end,proposal:true)))
                    .OrderBy(x=>x.card).ToArray();
                var newly=new HashSet<int>();
                for(var i=1;i<sequence.Length;i++){
                    if(sequence[i].start>=sequence[i-1].end)continue;
                    if(sequence[i].proposal)newly.Add(sequence[i].card);
                    if(sequence[i-1].proposal)newly.Add(sequence[i-1].card);
                }
                if(newly.Count==0)break;
                dropped.UnionWith(newly);
            }
            var accepted=proposals.Where(p=>!dropped.Contains(p.card)).ToArray();
            if(accepted.Length==0)break;
            foreach(var p in accepted){
                anchors[p.card]=(p.start,p.end);
                pending.Remove(p.card);
                var lastCard=p.card;
                // Consecutive identical observations right after the resolved card follow it,
                // mirroring pass 1 for cards matched directly.
                while(lastCard+1<seen.Length && lastCard+1<rows.Count &&
                      rows[lastCard+1].Outcome=="repeat_observation" &&
                      rows[lastCard+1].Card==lastCard+1 && seen[lastCard+1]==seen[p.card])
                    lastCard++;
                matches.Add(new CardMatch(p.card,lastCard,p.start,p.end-p.start,p.score));
                var index=rows.FindIndex(r=>r.Card==p.card);
                rows[index]=new CardDiagnosis(p.card,"matched",p.score,p.start,p.end-p.start);
                covered+=p.end-p.start;
            }
        }
        matches.Sort((a,b)=>a.FirstCard.CompareTo(b.FirstCard));
    }

    // V438-P12 pass 2B: conservative temporal disambiguation of repeated cards.
    // Runs only after pass 2 and only on cards still ambiguous_repeat. A card is resolved only when
    //   - confirmed anchors exist on BOTH sides (previous and next card);
    //   - the three visible-card times are finite, positive and strictly increasing
    //     (previous anchor < card < next anchor);
    //   - the anchor window spans at least 6 seconds (compressed or burst captures are ignored);
    //   - at least two distinct top-scoring occurrences fit inside the line window [prevEnd, nextStart];
    //   - the best occurrence has line-position error <= 0.14 against the observed time fraction,
    //     and beats the second-best occurrence by at least 0.12.
    // timeFrac = (cardTime - prevTime) / (nextTime - prevTime)
    // lineFrac = (occurrenceCenter - prevAnchorCenter) / (nextAnchorCenter - prevAnchorCenter)
    // Proposals that break strict order or overlap are dropped; if two proposals conflict, both are
    // dropped. Never guesses. Generic: no song, artist or VideoId is referenced.
    private const double TemporalMinWindowSeconds=6.0;
    private const double TemporalMaxBestError=0.14;
    private const double TemporalMinMargin=0.12;

    private static void DisambiguateByTime(List<CardMatch> matches,List<CardDiagnosis> rows,
        Dictionary<int,(int start,int end,double score)[]> repeats,string[] seen,double[] cardTimes,ref int covered)
    {
        static bool ValidTime(double t)=>double.IsFinite(t) && t>0;
        var anchors=new SortedDictionary<int,(int start,int end)>();
        foreach(var m in matches)anchors[m.FirstCard]=(m.FirstLine,m.FirstLine+m.LineCount);
        if(anchors.Count<2)return;
        var proposals=new List<(int card,int start,int end,double score)>();
        foreach(var card in repeats.Keys.OrderBy(x=>x)){
            var index=rows.FindIndex(r=>r.Card==card);
            if(index<0 || rows[index].Outcome!="ambiguous_repeat")continue;
            int? prevCard=null,nextCard=null;
            foreach(var a in anchors){
                if(a.Key<card)prevCard=a.Key;
                else if(a.Key>card){nextCard=a.Key;break;}
            }
            if(prevCard==null || nextCard==null)continue;
            if(prevCard.Value>=cardTimes.Length || nextCard.Value>=cardTimes.Length || card>=cardTimes.Length)continue;
            var prevTime=cardTimes[prevCard.Value];var cardTime=cardTimes[card];var nextTime=cardTimes[nextCard.Value];
            if(!ValidTime(prevTime) || !ValidTime(cardTime) || !ValidTime(nextTime))continue;
            if(!(prevTime<cardTime && cardTime<nextTime))continue;
            if(nextTime-prevTime<TemporalMinWindowSeconds)continue;
            var prev=anchors[prevCard.Value];var next=anchors[nextCard.Value];
            if(next.start<=prev.end)continue;
            // One occurrence per distinct start: keep the best score, then the longest span.
            var fitting=repeats[card]
                .Where(c=>c.start>=prev.end && c.end<=next.start)
                .GroupBy(c=>c.start)
                .Select(g=>g.OrderByDescending(c=>c.score).ThenByDescending(c=>c.end-c.start).First())
                .OrderBy(c=>c.start).ToArray();
            if(fitting.Length<2)continue;
            var prevCenter=prev.start+(prev.end-prev.start)*0.5;
            var nextCenter=next.start+(next.end-next.start)*0.5;
            if(nextCenter<=prevCenter)continue;
            var timeFrac=(cardTime-prevTime)/(nextTime-prevTime);
            var ranked=fitting.Select(c=>{
                var center=c.start+(c.end-c.start)*0.5;
                var lineFrac=(center-prevCenter)/(nextCenter-prevCenter);
                return (cand:c,error:Math.Abs(timeFrac-lineFrac));
            }).OrderBy(x=>x.error).ToArray();
            var bestError=ranked[0].error;
            var secondError=ranked[1].error;
            if(bestError>TemporalMaxBestError || secondError-bestError<TemporalMinMargin)continue;
            var chosen=ranked[0].cand;
            proposals.Add((card,chosen.start,chosen.end,chosen.score));
        }
        if(proposals.Count==0)return;
        var dropped=new HashSet<int>();
        while(true){
            var sequence=anchors.Select(a=>(card:a.Key,start:a.Value.start,end:a.Value.end,proposal:false))
                .Concat(proposals.Where(p=>!dropped.Contains(p.card)).Select(p=>(card:p.card,start:p.start,end:p.end,proposal:true)))
                .OrderBy(x=>x.card).ToArray();
            var newly=new HashSet<int>();
            for(var i=1;i<sequence.Length;i++){
                if(sequence[i].start>=sequence[i-1].end)continue;
                if(sequence[i].proposal)newly.Add(sequence[i].card);
                if(sequence[i-1].proposal)newly.Add(sequence[i-1].card);
            }
            if(newly.Count==0)break;
            dropped.UnionWith(newly);
        }
        foreach(var p in proposals.Where(p=>!dropped.Contains(p.card))){
            var lastCard=p.card;
            while(lastCard+1<seen.Length && lastCard+1<rows.Count &&
                  rows[lastCard+1].Outcome=="repeat_observation" &&
                  rows[lastCard+1].Card==lastCard+1 && seen[lastCard+1]==seen[p.card])
                lastCard++;
            matches.Add(new CardMatch(p.card,lastCard,p.start,p.end-p.start,p.score));
            var index=rows.FindIndex(r=>r.Card==p.card);
            rows[index]=new CardDiagnosis(p.card,"matched",p.score,p.start,p.end-p.start);
            covered+=p.end-p.start;
        }
        matches.Sort((a,b)=>a.FirstCard.CompareTo(b.FirstCard));
    }

    // V438-P13 pass 2C: monotonic arc consistency across consecutive ambiguous_repeat cards
    // (for example Chorus -> Bridge -> Chorus). Runs after pass 2 and pass 2B, and only when at
    // least one confirmed anchor exists. Inside each gap delimited by confirmed anchors (before the
    // first anchor, between two anchors, after the last anchor) the remaining ambiguous_repeat cards
    // are taken in card order. Each card starts with its distinct-start top-scoring occurrences that
    // fit inside the gap window. Forward pruning keeps only occurrences that start at or after the
    // earliest end of the previous card's domain; backward pruning keeps only occurrences that end at
    // or before the latest start of the next card's domain. If any domain becomes empty, the gap has
    // no valid monotonic assignment (for example scrambled cards): pruning is discarded and nothing
    // in that gap is resolved. After convergence, a card whose domain has exactly one distinct start
    // is proposed; proposals that break strict order or overlap are dropped. Cards with two or more
    // surviving starts stay ambiguous_repeat. Returns the number of cards resolved.
    // Generic: no song, artist or VideoId is referenced.
    private static int DisambiguateByMonotonicOrder(List<CardMatch> matches,List<CardDiagnosis> rows,
        Dictionary<int,(int start,int end,double score)[]> repeats,string[] seen,int lineCount,ref int covered)
    {
        var anchors=new SortedDictionary<int,(int start,int end)>();
        foreach(var m in matches)anchors[m.FirstCard]=(m.FirstLine,m.FirstLine+m.LineCount);
        if(anchors.Count==0)return 0;
        var anchorCards=anchors.Keys.ToArray();
        var gaps=new List<(int afterCard,int beforeCard,int lineLo,int lineHi)>();
        gaps.Add((-1,anchorCards[0],0,anchors[anchorCards[0]].start));
        for(var i=1;i<anchorCards.Length;i++)
            gaps.Add((anchorCards[i-1],anchorCards[i],anchors[anchorCards[i-1]].end,anchors[anchorCards[i]].start));
        gaps.Add((anchorCards[^1],int.MaxValue,anchors[anchorCards[^1]].end,lineCount));

        var proposals=new List<(int card,int start,int end,double score)>();
        foreach(var gap in gaps){
            var group=new List<int>();
            var domains=new List<List<(int start,int end,double score)>>();
            foreach(var card in repeats.Keys.OrderBy(x=>x)){
                if(card<=gap.afterCard || card>=gap.beforeCard)continue;
                var index=rows.FindIndex(r=>r.Card==card);
                if(index<0 || rows[index].Outcome!="ambiguous_repeat")continue;
                var domain=repeats[card]
                    .Where(c=>c.start>=gap.lineLo && c.end<=gap.lineHi)
                    .GroupBy(c=>c.start)
                    .Select(g=>g.OrderByDescending(c=>c.score).ThenByDescending(c=>c.end-c.start).First())
                    .OrderBy(c=>c.start).ToList();
                if(domain.Count==0)continue;
                group.Add(card);
                domains.Add(domain);
            }
            var m=group.Count;
            if(m<2)continue;
            var aborted=false;var converged=false;
            var limit=domains.Sum(d=>d.Count)+2;
            for(var iteration=0;iteration<limit && !converged;iteration++){
                var changed=false;
                for(var k=1;k<m && !aborted;k++){
                    var minPrevEnd=domains[k-1].Min(c=>c.end);
                    var kept=domains[k].Where(c=>c.start>=minPrevEnd).ToList();
                    if(kept.Count!=domains[k].Count){changed=true;domains[k]=kept;}
                    if(domains[k].Count==0)aborted=true;
                }
                for(var k=m-2;k>=0 && !aborted;k--){
                    var maxNextStart=domains[k+1].Max(c=>c.start);
                    var kept=domains[k].Where(c=>c.end<=maxNextStart).ToList();
                    if(kept.Count!=domains[k].Count){changed=true;domains[k]=kept;}
                    if(domains[k].Count==0)aborted=true;
                }
                if(aborted)break;
                converged=!changed;
            }
            // Empty domain: impossible order, abort this gap. Not converged within the bound: no guess.
            if(aborted || !converged)continue;
            for(var k=0;k<m;k++){
                if(domains[k].Count!=1)continue;
                var chosen=domains[k][0];
                proposals.Add((group[k],chosen.start,chosen.end,chosen.score));
            }
        }
        if(proposals.Count==0)return 0;
        var dropped=new HashSet<int>();
        while(true){
            var sequence=anchors.Select(a=>(card:a.Key,start:a.Value.start,end:a.Value.end,proposal:false))
                .Concat(proposals.Where(p=>!dropped.Contains(p.card)).Select(p=>(card:p.card,start:p.start,end:p.end,proposal:true)))
                .OrderBy(x=>x.card).ToArray();
            var newly=new HashSet<int>();
            for(var i=1;i<sequence.Length;i++){
                if(sequence[i].start>=sequence[i-1].end)continue;
                if(sequence[i].proposal)newly.Add(sequence[i].card);
                if(sequence[i-1].proposal)newly.Add(sequence[i-1].card);
            }
            if(newly.Count==0)break;
            dropped.UnionWith(newly);
        }
        var accepted=0;
        foreach(var p in proposals.Where(p=>!dropped.Contains(p.card))){
            var index=rows.FindIndex(r=>r.Card==p.card);
            if(index<0 || rows[index].Outcome!="ambiguous_repeat")continue;
            var lastCard=p.card;
            while(lastCard+1<seen.Length && lastCard+1<rows.Count &&
                  rows[lastCard+1].Outcome=="repeat_observation" &&
                  rows[lastCard+1].Card==lastCard+1 && seen[lastCard+1]==seen[p.card])
                lastCard++;
            matches.Add(new CardMatch(p.card,lastCard,p.start,p.end-p.start,p.score));
            rows[index]=new CardDiagnosis(p.card,"matched",p.score,p.start,p.end-p.start);
            covered+=p.end-p.start;
            accepted++;
        }
        matches.Sort((a,b)=>a.FirstCard.CompareTo(b.FirstCard));
        return accepted;
    }
    // Match complete, ordered lyric lines to visible cards. Leading artist/title cards
    // and repeated OCR observations are handled explicitly. Unmatched lyric lines are
    // reported as partial coverage and are never invented or silently filled.
    internal static CardMatch[] MatchCards(string[] lines,string[] cards,string? title,string? artist,
        double minimumConfidence,out int coveredLines)=>
        MatchCards(lines,cards,title,artist,minimumConfidence,null,out coveredLines);

    // V438-P12: same matcher; cardTimes (visible-card start seconds, one per card) enables the
    // conservative temporal pass 2B. Null keeps the P5 behavior exactly.
    internal static CardMatch[] MatchCards(string[] lines,string[] cards,string? title,string? artist,
        double minimumConfidence,double[]? cardTimes,out int coveredLines)
    {
        var run=Evaluate(lines,cards,title,artist,minimumConfidence,cardTimes);
        coveredLines=run.Covered;
        return run.Matches;
    }

    internal sealed record CardDiagnosis(int Card,string Outcome,double MaxScore,int FirstLine,int LineCount);

    internal sealed record CardDiagnosisSummary(bool InputRejected,int Matched,int BelowConfidence,
        int AmbiguousRepeat,int ShortCard,int Metadata,int RepeatObservation,int EmptyText,
        double MaxScore,CardDiagnosis[] Cards)
    {
        internal string Format()=>InputRejected
            ?"diag=entrada_rejeitada"
            :$"diag=matched:{Matched} below_conf:{BelowConfidence} ambiguous:{AmbiguousRepeat} "+
             $"short:{ShortCard} meta:{Metadata} repeat_obs:{RepeatObservation} empty:{EmptyText} "+
             $"max_score:{MaxScore.ToString("0.000",CultureInfo.InvariantCulture)}";
    }

    // V438-P1 shadow-only mirror of MatchCards. Same normalization, order, threshold and
    // ambiguity rule; it only labels why each card was accepted or skipped. It never
    // changes MatchCards results, timing, vocal status or projection authority.
    // V438-P2 keeps this mirror on the same shared evaluation, including OCR cleaning.
    internal static CardDiagnosisSummary DiagnoseCards(string[] lines,string[] cards,string? title,string? artist,
        double minimumConfidence)=>
        DiagnoseCards(lines,cards,title,artist,minimumConfidence,null);

    internal static CardDiagnosisSummary DiagnoseCards(string[] lines,string[] cards,string? title,string? artist,
        double minimumConfidence,double[]? cardTimes)
    {
        var run=Evaluate(lines,cards,title,artist,minimumConfidence,cardTimes);
        if(run.InputRejected)
            return new CardDiagnosisSummary(true,0,0,0,0,0,0,0,0,Array.Empty<CardDiagnosis>());
        var rows=run.Rows;
        int Count(string outcome)=>rows.Count(x=>x.Outcome==outcome);
        return new CardDiagnosisSummary(false,Count("matched"),Count("below_confidence"),Count("ambiguous_repeat"),
            Count("short_card"),Count("metadata"),Count("repeat_observation"),Count("empty_text"),
            rows.Length==0?0:rows.Max(x=>x.MaxScore),rows);
    }

    // Strict callers retain full-coverage behavior.
    internal static bool Covers(string[] lines,string[] cards)
    {
        var matches=MatchCards(lines,cards,null,null,1.0,out var covered);
        return matches.Length>=2 && covered==lines.Length;
    }
}
