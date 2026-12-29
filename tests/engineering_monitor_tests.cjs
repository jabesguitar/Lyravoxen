"use strict";
const {auditReceipts}=require("../tools/engineering-monitor/audit-receipts.cjs");
function runTests(audit){
  const due="2026-12-15T05:10:00Z", early="2026-12-15T05:07:20Z", done="2026-12-15T05:07:26Z", now=Date.parse("2026-12-15T06:00:00Z");
  const slot={id:"one",scheduled_at:due},start={slot_id:"one",phase:"start",at:early},finish={slot_id:"one",phase:"finish",at:done,outcome:"delivery",evidence:[{kind:"test",url:"https://github.com/jabesguitar/Lyravoxen/actions/runs/123"}]};
  let count=0;
  function expect(receipts,when,status,alerts){
    const r=audit({expected:[slot],receipts},when);
    if(r.rows[0].status!==status||r.alert_count!==alerts||r.verified_deliveries!==0)throw Error("unexpected "+JSON.stringify(r));count++;
  }
  expect([],now,"missing_start",1);
  expect([],Date.parse("2026-12-15T05:11:00Z"),"awaiting_start",0);
  expect([],Date.parse("2026-12-15T05:00:00Z"),"pending",0);
  expect([start],now,"overdue_finish",1);
  expect([start],Date.parse("2026-12-15T05:10:00Z"),"in_progress",0);
  expect([start,finish],now,"evidence_declared_review_required",0);
  expect([start,{...finish,evidence:[]}],now,"missing_evidence",1);
  expect([start,{...finish,evidence:[{kind:"test",url:"https://example.com/123"}]}],now,"missing_evidence",1);
  expect([start,{...finish,outcome:"completed"}],now,"no_delivery",1);
  expect([start,{...finish,outcome:"blocked"}],now,"blocked",1);
  expect([start,start,finish],now,"duplicate_receipt",1);
  expect([finish],now,"missing_start",1);
  expect([start,{...finish,at:"2026-12-15T05:06:00Z"}],now,"invalid_receipt_order",1);
  expect([start,{...finish,at:"2026-12-15T06:01:00Z"}],now,"invalid_receipt_time",1);
  for(const snapshot of [{expected:[slot,slot],receipts:[]},{expected:[slot],receipts:[{...start,slot_id:"other"}]},{expected:[{...slot,scheduled_at:"2026-12-15T05:10:00"}],receipts:[]}]){
    let rejected=false;try{audit(snapshot,now)}catch{rejected=true}if(!rejected)throw Error("invalid input accepted");count++;
  }
  const lateStart={...start,at:"2026-12-15T05:31:00Z"};
  const lateFinish={...finish,at:"2026-12-15T05:55:00Z"};
  for(const [receipts,wanted] of [
    [[lateStart],["late_start"]],
    [[lateStart,lateFinish],["late_start","late_finish"]],
    [[start,{...finish,at:"2026-12-15T05:31:00Z"}],["late_finish"]],
    [[start,{...finish,at:"2026-12-15T05:30:00Z"}],[]],
  ]){
    const r=audit({expected:[slot],receipts},now);
    if(JSON.stringify(r.rows[0].timing_violations)!==JSON.stringify(wanted)||r.alert_count!==(wanted.length?1:0)||r.verified_deliveries!==0)throw Error("unexpected timing "+JSON.stringify(r));
    count++;
  }
  return count;
}
console.log("Receipt auditor cases passed: "+runTests(auditReceipts));
