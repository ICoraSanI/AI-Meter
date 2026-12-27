// Read only rendered usage panels. Never request a page or inspect browser storage.
function limits(text){
 const lines=text.replace(/[\u2010-\u2015]/g,'-').split(/\n/).map(x=>x.trim()).filter(Boolean)
 if(!lines.some(s=>/^(?:your |gemini )?usage limits$/i.test(s)))return null
 const data={}
 for(let i=0;i<lines.length;i++){
  const m=lines[i].match(/^(?:(?:current|your) )?(weekly|daily|7[- ]day|5[- ]hour|five[- ]hour)(?: (?:usage|window|limit|limits|session)){0,2}\s*[:\-]?\s*(.*)$/i)
  if(!m)continue
  const key=/^(5|five)/i.test(m[1])?'five':/^daily/i.test(m[1])?'day':'week'
  const value=m[2]||lines[i+1]||''
  const p=value.match(/^(\d{1,3}(?:[.,]\d+)?)\s*%\s*(used|consumed|remaining|left)\b/i)
  if(!p)continue
  const n=Number(p[1].replace(',','.'))
  if(n>100||key in data)return null
  data[key]=/remaining|left/i.test(p[2])?+(100-n).toFixed(2):n
 }
 return Object.keys(data).length?data:null
}
if(typeof module!=='undefined')module.exports=limits
else{
 let last='',busy=false
 async function update(){
  if(document.hidden||busy)return
  const panels=document.querySelectorAll('dialog[open],[role="dialog"],mat-dialog-container,[class*="usage-limit" i],usage-limits')
  for(const panel of panels){
   if(!panel.getClientRects().length||panel.closest('[contenteditable=true],message-content,user-query,model-response'))continue
   const values=limits(panel.innerText)
   if(!values)continue
   const next=JSON.stringify(values)
   if(last===next)return
   busy=true
   try{const response=await chrome.runtime.sendMessage(values);if(response?.ok)last=next}catch{}finally{busy=false}
   return
  }
  last=''
 }
 document.addEventListener('visibilitychange',update)
 setInterval(update,3000)
 update()
}
