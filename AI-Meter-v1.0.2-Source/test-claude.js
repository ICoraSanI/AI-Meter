const fs=require('fs'),path=require('path'),assert=require('node:assert/strict')
const temp=fs.mkdtempSync(path.join(require('os').tmpdir(),'AI-Meter-Claude-'))
const exe=path.resolve('Bridge-test.exe')
const snapshot=path.join(temp,'claude-limits.json')
function send(id,info){
 const r=require('child_process').spawnSync(exe,['--claude',id],{input:JSON.stringify(info),cwd:temp,windowsHide:true})
 assert.equal(r.status,0)
}
try{
 fs.writeFileSync(path.join(temp,'claude-session'),'active')
 const event={private:'excluded',rate_limits:{five_hour:{used_percentage:0},seven_day:{used_percentage:31.5}}}
 send('inactive',event);assert.ok(!fs.existsSync(snapshot))
 send('active',{rate_limits:{five_hour:{used_percentage:30,resets_at:1},seven_day:{used_percentage:120}}});assert.ok(!fs.existsSync(snapshot))
 send('active',event);const d=JSON.parse(fs.readFileSync(snapshot));assert.equal(d.five,0);assert.equal(d.week,31.5);assert.deepEqual(Object.keys(d).sort(),['at','five','week'])
 fs.unlinkSync(path.join(temp,'claude-session'))
 send('active',{rate_limits:{five_hour:{used_percentage:83}}});assert.equal(JSON.parse(fs.readFileSync(snapshot)).five,0)
 console.log('Claude status line, privacy, invalid data and disconnect tests passed')
}finally{for(const n of ['claude-session','claude-limits.json'])fs.rmSync(path.join(temp,n),{force:true});fs.rmdirSync(temp)}
