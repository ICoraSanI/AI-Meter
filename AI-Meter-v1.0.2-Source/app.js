const $=q=>document.querySelector(q), all=q=>[...document.querySelectorAll(q)]
const host=window.chrome?.webview,send=x=>host?.postMessage(x)
const names=['GPT / Codex','Claude','Gemini']
const tips=['Sign in with ChatGPT','Start a Claude Code session. Use it once to receive limits.','Enable the extension, then open Settings → Usage Limits.']
let state={select:[0,0,0,0,0],toggle:[false,true,true,true],visible:[true,true,true],seg:[2,1,1,0,2],data:[null,null,null],monitor:''},mini=false
let enabled=false,claude=false,gptMessage='',screens=[]
function displays(list){
 screens=list
 const menu=$('#monitor')
 menu.replaceChildren(new Option('Primary display',''))
 list.forEach((s,i)=>menu.add(new Option('Display '+(s.id.match(/\d+$/)?.[0]||i+1)+' · '+s.width+' × '+s.height+(s.primary?' (main)':''),s.id)))
 const missing=state.monitor&&!list.some(s=>s.id===state.monitor)
 menu.value=missing?'':state.monitor||''
 $('#displayInfo').textContent=missing?'Selected display offline. Using primary.':list.length+' display'+(list.length===1?'':'s')+' detected'
 menu.onchange=()=>{state.monitor=menu.value;save();displays(screens)}
 render()
}
function connected(i){return !!state.data[i]?.auto}
function syncStatus(on){
 enabled=on
 if(!on)state.data[2]=null
 render()
}
function claudeState(on){
 claude=on;state.data[1]=null;save()
}
function receiveSnapshot(i,raw){
 try{
 const obj=JSON.parse(raw), at=obj.at
 if(!Number.isSafeInteger(at)||at>Date.now()+1000||at<Date.now()-600000)return false
 const d={at,auto:true}
 for(const k of ['day','week','five'])if(k in obj){
 if(!Number.isFinite(obj[k])||obj[k]<0||obj[k]>100)return false
 const reset=obj[k+'Reset']
 if(reset!=null){if(!Number.isSafeInteger(reset)||reset*1000<=Date.now())continue;d[k+'Reset']=reset}
 d[k]=obj[k]
 }
 if(Object.keys(d).length===2)return false
 if(state.data[i]?.at>=at)return true
 state.data[i]=d;save()
 return true
 }catch{return false}
}
function receiveGemini(raw){return enabled&&receiveSnapshot(2,raw)}
function receiveClaude(raw){return claude&&receiveSnapshot(1,raw)}
function gptStatus(message,values){
 gptMessage=message
 if(message==='Synced'&&values){
  state.data[0]={...values,at:Date.now(),auto:true}
  gptMessage=''
 }else if(message==='Checking...'){
  if(connected(0))gptMessage=''
  render();return
 }else if(message==='Limits unavailable'){
  state.data[0]={auto:true,at:Date.now()}
 }else if(!connected(0)||message==='Sign in again'||message==='Codex missing')state.data[0]=null
 else state.data[0].failed=true
 save()
}
function accounts(){if(!$('dialog').open)$('dialog').showModal();render()}
function save(){send('interval'+state.select[2]);const json=JSON.stringify(state);if(host)send('save'+json);else localStorage.setItem('aiMeter11',json);render()}
function action(el,fn){
 el.onclick=fn
 if(el.tagName==='SPAN'){el.tabIndex=0;el.role='button';el.onkeydown=e=>{if(['Enter',' '].includes(e.key)){e.preventDefault();fn()}}}
}
all('.provider').forEach((el,i)=>{
 el.querySelector('button').onclick=accounts
 const row=document.createElement('div');row.className='row'
 row.innerHTML='<div><label>'+names[i]+'</label><small></small></div><button></button><button>Disconnect</button>'
 const [sign,clear]=row.querySelectorAll('button')
 sign.onclick=()=>{
  if(!host){$('#feedback').textContent='Run AI-Meter.exe to connect.';return}
  if(i===2&&!enabled){send('enable');return}
  send(['login0','claudeOn','login2'][i])
 }
 clear.onclick=()=>{
  if(i===0){send('disconnectGPT');gptMessage='';state.data[0]=null;save()}
  else send(i===1?'claudeOff':'disable')
 }
 $('#accounts').append(row)
})
function accountRows(){
 all('#accounts .row').forEach((row,i)=>{
  const [sign,clear]=row.querySelectorAll('button')
  const active=connected(i),pending=[!!gptMessage,claude,enabled][i]
  sign.textContent=[active?'Refresh':'Connect',claude?'New session':'Start Claude',enabled?'Open Gemini':'Enable sync'][i]
  clear.hidden=!active&&!pending
  row.querySelector('small').textContent=i===0&&gptMessage?gptMessage:active?(Date.now()-state.data[i].at>=600000?'Stale · ':'Synced · ')+new Date(state.data[i].at).toLocaleTimeString():i===1&&claude?'Waiting for a Claude Code response':i===2&&enabled?'Waiting for the Usage Limits panel':tips[i]
 })
}
$('dialog').onclose=()=>{$('#feedback').textContent='';render()}
$('#done').onclick=()=>{$('dialog').close();showPage('overview');render()}
$('#manage').onclick=accounts
$('#empty button').onclick=accounts
action($('#appSetting span[style]'),accounts)

all('select:not(#monitor)').forEach((e,i)=>{e.setAttribute('aria-label',e.closest('.row').querySelector('label').textContent);e.onchange=()=>{state.select[i]=e.selectedIndex;save()}})
all('.toggle').forEach((e,i)=>{e.setAttribute('aria-label',e.closest('.row').querySelector('label').textContent);action(e,()=>{state.toggle[i]=!state.toggle[i];if(i===0)send('startup'+Number(state.toggle[i]));save()})})
all('.checks span').forEach((e,i)=>action(e,()=>{if(state.visible[i]&&state.visible.filter((v,j)=>v&&connected(j)).length===1)return;state.visible[i]=!state.visible[i];save()}))
all('.seg').forEach((g,i)=>[...g.children].forEach((e,j)=>action(e,()=>{state.seg[i]=j;save()})))
const system=matchMedia('(prefers-color-scheme:light)')
system.onchange=()=>render()
let expiry;function render(){clearTimeout(expiry);const waits=state.data.filter(Boolean).map(d=>600000+d.at-Date.now()).filter(t=>t>0);for(const entry of state.data)for(const k of ['day','five','week']){const t=entry?.[k+'Reset']*1000-Date.now();if(t>0)waits.push(t)}if(waits.length)expiry=setTimeout(render,Math.min(...waits)+5);
 const {select,toggle,visible,seg,data}=state
 const strip=$('#strip')
 const first=data.findIndex((d,i)=>connected(i))
 if(first>=0&&!visible.some((v,i)=>v&&connected(i)))visible[first]=true
 if(first<0)mini=false
 $('#manage').textContent='Manage accounts'
 $('#empty').hidden=first>=0
 $('#mini').disabled=first<0
 $('.foot').hidden=first<0
 $('.checks').closest('.row').querySelector('small').textContent=first<0?'Connect a provider first':'Choose one or more'
 accountRows()
 send('display'+(state.monitor||''))
 document.body.classList.toggle('light',select[1]===2||select[1]===0&&system.matches)
 document.body.classList.toggle('mono',!toggle[3])
 document.body.classList.toggle('comfortable',!!select[4])
 document.body.classList.toggle('mini',mini)
 all('select:not(#monitor)').forEach((e,i)=>e.selectedIndex=select[i])
 all('.toggle').forEach((e,i)=>{e.classList.toggle('on',toggle[i]);e.setAttribute('aria-pressed',toggle[i])})
 all('.checks span').forEach((e,i)=>e.classList.toggle('selected',visible[i]))
 all('.seg').forEach((g,i)=>[...g.children].forEach((e,j)=>{e.classList.toggle(i===4?'chosen':'active',seg[i]===j);e.setAttribute('aria-pressed',seg[i]===j)}))
 strip.className=['taskbar','mode-'+['bar','pct','both'][seg[0]],seg[1]?'':'weekly-off',seg[2]?'':'no-words',seg[3]?'top-labels':'',['day','weekly',''][seg[4]]].join(' ')
 all('.provider').forEach((el,i)=>{
  const d=data[i],unit=all('.appunit')[i],old=d&&Date.now()-d.at>=600000
  el.classList.toggle('failed',!!d?.failed);unit.classList.toggle('failed',!!d?.failed)
  el.hidden=!connected(i)
  all('.checks span')[i].hidden=el.hidden
  unit.hidden=el.hidden||!visible[i]
  el.querySelector('.status').textContent=d?(old?'Stale · ':d.auto?'Synced - ':'Imported · ')+new Date(d.at).toLocaleTimeString([], {hour:'2-digit',minute:'2-digit'}):'Sign in'
  if(i===0){
   el.querySelector('.name').textContent='GPT / Codex'
   if(gptMessage)el.querySelector('.status').textContent=gptMessage
   else if(!d)el.querySelector('.status').textContent=host?'Connect GPT':'Open desktop app'
  }
  const five=d?.day==null&&d?.five!=null
  const labels=[five?'5-hour':'Daily','Weekly']
  el.querySelector('.meter-head span').textContent=five?'5-hour window':"Today's limit"
  unit.querySelector('.word').textContent=five?'5h ':'Day '
  el.querySelector('.percent small').textContent=labels[0]+' used'
  ;[five?'five':'day','week'].forEach((key,j)=>{
   const n=old||d?.failed||(d?.[key+'Reset']&&d[key+'Reset']*1000<=Date.now())?null:d?.[key],s=n==null?'—':n+'%'
   el.querySelectorAll('.percent')[j].firstChild.nodeValue=s
   el.querySelectorAll('.fill')[j].style.width=(n??0)+'%'
   unit.querySelectorAll('.meterline i')[j].style.width=(n??0)+'%'
   unit.querySelectorAll('.word')[j].nextSibling.nodeValue=s
   unit.querySelectorAll('.meterline')[j].style.borderStyle=n==null?'dashed':'solid'
   el.querySelectorAll('.track')[j].title=n==null?'Limit unavailable':s+' used'
  })
  unit.title=names[i]+(old?' • Stale':d?.auto?' • '+names[i]+' sync':d?' • Imported summary':' • Limit unavailable')
 })
 $('.foot span').textContent=data.filter(d=>d?.auto).length+' connected'
 send('layout'+[mini?1:0,mini?strip.offsetWidth:430,mini?strip.offsetHeight:Math.max($('dialog').open?510:0,$('.app').offsetHeight),select[3],select[0],Number(toggle[1])].join(','))
}
function compact(on){mini=on;render();if(on)$('#strip').focus()}
$('#mini').onclick=()=>compact(true)
$('#strip').onclick=()=>compact(false)
$('#strip').onkeydown=e=>{if(['Enter',' ','Escape'].includes(e.key))compact(false)}
all('.nav button').forEach(b=>b.addEventListener('click',()=>{window.scrollTo(0,0);render()}))
function init(s,start){if(s)state=JSON.parse(s);state.data=[null,null,null];state.toggle[0]=start;state.toggle[2]=false;send('interval'+state.select[2]);render()}
$('select[aria-label="Automatic refresh"]').disabled=!host
all('.toggle')[2].closest('.row').classList.add('disabled')
all('.toggle')[2].onclick=null;all('.toggle')[2].onkeydown=null
all('.toggle')[2].closest('.row').querySelector('small').textContent='Connection status is shown in Manage accounts'
all('select:not(#monitor)')[2].closest('.row').querySelector('small').textContent='Check Claude and Gemini updates'
if(host)send('ready');else init(localStorage.getItem('aiMeter11'),false)
document.addEventListener("visibilitychange",()=>{if(!document.hidden)render()});

