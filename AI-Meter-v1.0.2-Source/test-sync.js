const assert=require('node:assert/strict'),fs=require('fs'),path=require('path'),vm=require('vm'),crypto=require('crypto')
const manifest=require('./extension/manifest.json')
const id=crypto.createHash('sha256').update(Buffer.from(manifest.key,'base64')).digest('hex').slice(0,32).replace(/./g,x=>String.fromCharCode(97+parseInt(x,16)))
const origin='chrome-extension://'+id+'/'
const parse=require('./extension/limits.js')
assert.equal(parse("weekly 90% used"),null)
assert.equal(parse("Usage limits\nWeekly 120% used"),null)
assert.equal(parse("Usage limits\nWeekly 50%"),null)
assert.equal(parse("Usage limits\nWeekly 3% left\nWeekly 7% used"),null)
const dir=fs.mkdtempSync(path.join(require('os').tmpdir(),'AI-Meter-test-'))
function send(obj,from=origin){
 const bytes=Buffer.from(JSON.stringify(obj)),header=Buffer.alloc(4)
 header.writeUInt32LE(bytes.length)
 return require('child_process').spawnSync(path.resolve('Bridge-test.exe'),[from],{cwd:dir,input:Buffer.concat([header,bytes]),windowsHide:true})
}
try{
 assert.equal(send({week:1}).status,2)
 fs.writeFileSync(path.join(dir,'enabled'),'1')
 assert.equal(send({week:1},'bad').status,1)
 assert.equal(send({extra:4}).status,5)
 assert.equal(send({day:-1}).status,7)
 let worker,read
 const chrome={runtime:{id,onMessage:{addListener:fn=>worker=fn},sendMessage:data=>new Promise(resolve=>worker(data,{id,frameId:0,url:'https://gemini.google.com/app'},resolve)),sendNativeMessage:(name,data,reply)=>{
 assert.equal(name,'local.aimeter.gemini')
 const r=send(data)
 assert.equal(r.status,0)
 assert.equal(r.stdout.readUInt32LE(),r.stdout.length-4)
 reply(JSON.parse(r.stdout.subarray(4)))
 }}}
 vm.runInNewContext(fs.readFileSync('extension/worker.js','utf8'),{chrome,URL})
 const panel={innerText:'Usage limits\n5-hour limit\n0% used\nWeekly limit\n43.5% remaining',getClientRects:()=>[1],closest:()=>false}
 const document={hidden:false,querySelectorAll:()=>[panel],addEventListener:()=>{}}
 vm.runInNewContext(fs.readFileSync('extension/limits.js','utf8'),{chrome,document,setInterval:fn=>read=fn})
 const snapshot=JSON.parse(fs.readFileSync(path.join(dir,'gemini.json')))
 assert.equal(snapshot.week,56.5);assert.equal(snapshot.five,0)
 assert.deepEqual(Object.keys(snapshot).sort(),['at','five','week'])
 console.log('Mock Gemini panel -> extension -> Windows bridge passed')
}finally{for(const name of ['enabled','gemini.json'])fs.rmSync(path.join(dir,name),{force:true});fs.rmdirSync(dir)}
