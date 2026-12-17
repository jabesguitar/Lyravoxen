using System.Text.Json;
using Lyravoxen.Services;

int first=int.Parse(args[0]),count=int.Parse(args[1]);
if(first<0||count<1||count>256||first+count>4096) return 2;
var failures=new List<int>();var families=new Dictionary<string,int>();
for(int i=first;i<first+count;i++){
    var rng=new Random(20261216+i);
    double r=1+rng.NextDouble()*100, p=1+rng.NextDouble()*100;
    double len=3+rng.NextDouble()*7, scale=.75+rng.NextDouble()*.5;
    double r2=r+len+rng.NextDouble()*8+.1;
    double p2=p+len*scale+rng.NextDouble()*8+.1;
    double len2=3+rng.NextDouble()*7, scale2=.75+rng.NextDouble()*.5;
    var anchors=new PlaybackReferenceAnchor[]{
        new(r,p,"verse","1"),new(r+len,p+len*scale,"verse","1"),
        new(r2,p2,"verse","2"),new(r2+len2,p2+len2*scale2,"verse","2")};
    int mode=i%8;string family="";bool ok=false;
    switch(mode){
        case 0:case 1:
            family=mode==0?"affine_first":"affine_after_cut";
            if(DiscontinuousOccurrenceTransfer.TryCreate(anchors,out var m)){
                double start=mode==0?r:r2,target=mode==0?p:p2,span=mode==0?len:len2,s=mode==0?scale:scale2;
                double x=start+span*.17,y=start+span*.83;
                ok=m!("verse",mode==0?"1":"2",x,y,out var a,out var b)&&Math.Abs(a-(target+(x-start)*s))<1e-8&&Math.Abs(b-(target+(y-start)*s))<1e-8;
            }break;
        case 2:
            family="cross_gap_rejected";
            ok=DiscontinuousOccurrenceTransfer.TryCreate(anchors,out var g)&&!g!("verse","1",r+len*.8,r2+.1,out _,out _);break;
        case 3:
            family="wrong_occurrence_rejected";
            ok=DiscontinuousOccurrenceTransfer.TryCreate(anchors,out var h)&&!h!("verse","wrong",r+.1,r+.2,out _,out _);break;
        case 4:
            family="contradictory_boundary_rejected";
            anchors[2]=anchors[2] with {ReferenceSeconds=r+len,PlaybackSeconds=p+len*scale+.5};
            ok=!DiscontinuousOccurrenceTransfer.TryCreate(anchors,out _);break;
        case 5:
            family="overlap_rejected";
            anchors[2]=anchors[2] with {ReferenceSeconds=r+len-.1};
            ok=!DiscontinuousOccurrenceTransfer.TryCreate(anchors,out _);break;
        case 6:
            family="snapshot_immutable";
            if(DiscontinuousOccurrenceTransfer.TryCreate(anchors,out var k)){
                anchors[0]=anchors[0] with {PlaybackSeconds=p+50};
                ok=k!("verse","1",r+.2,r+.4,out var a,out _)&&Math.Abs(a-(p+.2*scale))<1e-8;
            }break;
        case 7:
            family="nonfinite_rejected";
            anchors[3]=anchors[3] with {PlaybackSeconds=double.NaN};
            ok=!DiscontinuousOccurrenceTransfer.TryCreate(anchors,out _);break;
    }
    families[family]=families.GetValueOrDefault(family)+1;
    if(!ok)failures.Add(i);
}
Console.WriteLine(JsonSerializer.Serialize(new{first,count,passed=count-failures.Count,failures,families,synthetic=true,acousticVerified=false}));
return failures.Count==0?0:1;
