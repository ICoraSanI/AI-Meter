chrome.runtime.onMessage.addListener((data,sender,reply)=>{
 if(sender.id!==chrome.runtime.id||sender.frameId!==0||new URL(sender.url).origin!=='https://gemini.google.com')return
 if(!data||!Object.keys(data).length||!Object.entries(data).every(([k,n])=>['day','five','week'].includes(k)&&Number.isFinite(n)&&n>=0&&n<=100))return
 chrome.runtime.sendNativeMessage('local.aimeter.gemini',data,result=>{
  if(chrome.runtime.lastError)reply({ok:false})
  else reply(result)
 })
 return true
})
