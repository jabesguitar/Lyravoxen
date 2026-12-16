using Lyravoxen.Services;
var q = new KaggleResearchRequest("job-001",new string('a',64),new string('b',64),"chroma","1.0",3,10,1800,true,true,true);
var r = new KaggleResearchResponse(1,KaggleResearchJobContract.Fingerprint(q),q.EngineId,q.EngineVersion,
    q.RecordingSha256,q.ReferenceSha256,"complete",new [] {
    new KaggleOccurrenceCandidate(0,0.5,1.4,.9),new KaggleOccurrenceCandidate(2,5,6,.7)},false);
var count=0;
void Check(bool ok,string name) {if(!ok)throw new Exception(name); count++;Console.WriteLine("PASS: "+name);}
bool Review(KaggleResearchRequest request,KaggleResearchResponse response) =>
    KaggleResearchJobContract.TryReview(request,response,out _);
Check(KaggleResearchJobContract.TryReview(q,r,out var review) && review is {RequiresReview:true,CanProject:false}
    && review.Occurrences.Count==2,"partial evidence is review only, not projection");
Check(!Review(q with {ExplicitConsent=false},r),"no consent");
Check(!Review(q with {InputAuthorized=false},r),"no authorized input");
Check(!Review(q with {PrivateNotebook=false},r),"reject public notebook");
Check(!Review(q with {MaxRuntimeSeconds=3601},r),"reject unbounded runtime");
Check(!Review(q with {RequestId="job-002"},r),"stale request rejected");
Check(!Review(q with {RecordingSha256=new string('c',64)},r),"wrong recording rejected");
Check(!Review(q,r with {ReferenceSha256=new string('d',64)}),"wrong reference rejected");
Check(!Review(q,r with {EngineVersion="2.0"}),"wrong version rejected");
Check(!Review(q,r with {ClaimsValidated=true}),"remote self-certification rejected");
Check(!Review(q,r with {Status="running"}),"running is not complete");
Check(!Review(q,r with {ProtocolVersion=2}),"wrong protocol");
Check(!Review(q,r with {Occurrences=null}),"null collection");
Check(!Review(q,r with {Occurrences=new[]{new KaggleOccurrenceCandidate(0,double.NaN,1,.8)}}),"nonfinite time");
Check(!Review(q,r with {Occurrences=new[]{new KaggleOccurrenceCandidate(0,1,11,.8)}}),"outside recording");
Check(!Review(q,r with {Occurrences=new[]{new KaggleOccurrenceCandidate(0,1,2,1.2)}}),"invalid confidence");
Check(!Review(q,r with {Occurrences=new[]{new KaggleOccurrenceCandidate(0,1,2,.8),new KaggleOccurrenceCandidate(0,3,4,.8)}}),"duplicate occurrence");
Check(!Review(q,r with {Occurrences=new[]{new KaggleOccurrenceCandidate(3,1,2,.8)}}),"unexpected occurrence");
var mutable = new List<KaggleOccurrenceCandidate>{new(0,1,2,.7)};
Check(KaggleResearchJobContract.TryReview(q,r with {Occurrences=mutable},out var copied) && copied!=null,"immutable snapshot accepted");
mutable.Clear();
Check(copied!.Occurrences.Count==1,"mutating remote list cannot change review");
Console.WriteLine($"PASS: {count} research contract tests; no Kaggle network or acoustic acceptance");
