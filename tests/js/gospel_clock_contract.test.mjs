import assert from 'node:assert/strict';
import {verifyClockSamples} from './gospel_player_probe.mjs';
const a={playing:true,error:null,videoId:'fixture0001',seconds:2,duration:90};
const b={...a,seconds:3.8};
assert.equal(verifyClockSamples(a,b,a.videoId),true);
for(const change of [{seconds:NaN},{seconds:Infinity},{seconds:2},{seconds:20},{duration:91},{duration:Infinity},{videoId:'fixture0002'},{playing:false},{error:150},{seconds:-1}]) assert.equal(verifyClockSamples(a,{...b,...change},a.videoId),false);
assert.equal(verifyClockSamples({...a,seconds:NaN},b,a.videoId),false);
console.log('PASS: 12 clock-sample contract checks; no actual playback');
