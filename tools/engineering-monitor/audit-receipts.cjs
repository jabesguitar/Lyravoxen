"use strict";
// Read-only receipt auditor. No scheduler, secrets, API calls or writes.
function auditReceipts(snapshot, now, graceMinutes=20) {
  if (!Number.isFinite(now) || !Number.isInteger(graceMinutes) || graceMinutes<0 || graceMinutes>1440) throw Error("invalid clock or grace");
  if (!snapshot || !Array.isArray(snapshot.expected) || !Array.isArray(snapshot.receipts)) throw Error("expected and receipts arrays required");
  const parseTime=(s)=>{if(typeof s!=="string"||!/(Z|[+-]\d\d:\d\d)$/.test(s)||!Number.isFinite(Date.parse(s)))throw Error("timestamp requires timezone");return Date.parse(s)};
  const grace=graceMinutes*60000, expected=new Map(), receipts=new Map();
  for(const s of snapshot.expected){
    if(typeof s.id!=="string"||!s.id.trim()||expected.has(s.id))throw Error("invalid or duplicate slot id");
    expected.set(s.id,parseTime(s.scheduled_at));
    receipts.set(s.id,[]);
  }
  if(!expected.size)throw Error("empty schedule");
  for(const r of snapshot.receipts){
    if(!expected.has(r.slot_id)||!["start","finish"].includes(r.phase))throw Error("unknown slot or phase");
    receipts.get(r.slot_id).push({...r,time:parseTime(r.at)});
  }
  const rows=[];
  for(const [id,due] of expected){
    const items=receipts.get(id), starts=items.filter(r=>r.phase==="start"), finishes=items.filter(r=>r.phase==="finish");
    let status;
    if(starts.length>1||finishes.length>1)status="duplicate_receipt";
    else if(items.some(r=>r.time>now||r.time<due-grace))status="invalid_receipt_time";
    else if(finishes.length&&!starts.length)status="missing_start";
    else if(finishes.length&&finishes[0].time<starts[0].time)status="invalid_receipt_order";
    else if(finishes.length){
      const finish=finishes[0];
      if(finish.outcome!=="delivery")status=finish.outcome==="blocked"?"blocked":"no_delivery";
      else if(!Array.isArray(finish.evidence)||!finish.evidence.some(e=>e&&["commit","test","diagnosis","unblock"].includes(e.kind)&&typeof e.url==="string"&&/^https:\/\/github\.com\/jabesguitar\/Lyravoxen\/(?:commit\/[0-9a-f]{7,40}|actions\/runs\/[0-9]+|issues\/[0-9]+#issuecomment-[0-9]+)$/.test(e.url)))status="missing_evidence";
      else status="evidence_declared_review_required";
    }else if(starts.length)status=now>Math.max(due,starts[0].time)+grace?"overdue_finish":"in_progress";
    else status=now>due+grace?"missing_start":now>=due?"awaiting_start":"pending";
    const timing_violations=[];
    if(starts.length===1&&starts[0].time>due+grace)timing_violations.push("late_start");
    if(finishes.length===1&&starts.length===1&&finishes[0].time>Math.max(due,starts[0].time)+grace)timing_violations.push("late_finish");
    rows.push({slot_id:id,status,timing_violations});
  }
  const nonAlarm=new Set(["pending","awaiting_start","in_progress","evidence_declared_review_required"]);
  return {rows,alert_count:rows.filter(r=>!nonAlarm.has(r.status)||r.timing_violations.length>0).length,verified_deliveries:0,note:"Evidence URLs are declarations, not verified deliveries; validate SHA, run, and logs independently."};
}
module.exports={auditReceipts};
if(require.main===module){try{const fs=require("node:fs");const file=process.argv[2];const now=process.argv[3];if(!file||!now||!/(Z|[+-]\d\d:\d\d)$/.test(now))throw Error("usage: node audit-receipts.cjs snapshot.json now-ISO-with-zone [grace-minutes]");const result=auditReceipts(JSON.parse(fs.readFileSync(file,"utf8")),Date.parse(now),process.argv[4]===undefined?20:Number(process.argv[4]));console.log(JSON.stringify(result,null,2));process.exitCode=result.alert_count?2:0;}catch(e){console.error(e.message);process.exitCode=1;}}
