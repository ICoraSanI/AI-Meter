using System;
using System.IO;
using Microsoft.Win32;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using Map=System.Collections.Generic.Dictionary<string,object>;
partial class PanelHost {
 readonly Timer gptTimer=new Timer();
 Process server;
 bool checking;
 int generation;
 int delay=60;
 string activeFile{get{return Path.Combine(folder,"gpt-enabled");}}
 static string Locate(){
  try{
   using(var root=Registry.CurrentUser.OpenSubKey(@"Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\Repository\Packages")){
    if(root!=null)foreach(var name in root.GetSubKeyNames()){
     if(!name.StartsWith("OpenAI.Codex_",StringComparison.OrdinalIgnoreCase)||!name.EndsWith("__2p2nqsd0c76g0"))continue;
     using(var k=root.OpenSubKey(name)){
      var path=Path.Combine(Convert.ToString(k.GetValue("PackageRootFolder")),@"app\resources\codex.exe");
      if(File.Exists(path))return path;
     }
    }
   }
  }catch(Exception){}
  foreach(var dir in (Environment.GetEnvironmentVariable("PATH")??"").Split(';')){
   if(!Path.IsPathRooted(dir))continue;
   var path=Path.Combine(dir,"codex.exe");if(File.Exists(path))return path;
  }
  return null;
 }
 void StartGpt(){
  gptTimer.Tick+=(s,e)=>Fetch(false);
  FormClosed+=(s,e)=>{generation++;gptTimer.Dispose();StopServer();};
  if(File.Exists(activeFile))Fetch(false);
 }
 void StopServer(){
  var p=server;server=null;
  if(p==null)return;
  try{p.StandardInput.Close();if(!p.HasExited)p.Kill();}catch(Exception){}
  p.Dispose();
 }
 void Disconnect(){
  generation++;checking=false;gptTimer.Stop();StopServer();
  if(File.Exists(activeFile))File.Delete(activeFile);
 }
 static object Get(Map m,string k){object o;return m!=null&&m.TryGetValue(k,out o)?o:null;}
 static Map WindowsFor(Map result){
  var limits=Get(Get(result,"rateLimitsByLimitId") as Map,"codex") as Map??Get(result,"rateLimits") as Map;
  var values=new Map();
  foreach(string name in new[]{"primary","secondary"}){
   var item=Get(limits,name) as Map;
   var raw=Get(item,"usedPercent");
   if(!(raw is int||raw is decimal||raw is double))continue;
   double n=Convert.ToDouble(raw);
   string key;
   switch(Convert.ToString(Get(item,"windowDurationMins"))){
    case "300":key="five";break;
    case "1440":key="day";break;
    case "10080":key="week";break;
    default:continue;
   }
   long reset;
   if(long.TryParse(Convert.ToString(Get(item,"resetsAt")),out reset)&&reset>0){
    if(reset<=(DateTime.UtcNow-new DateTime(1970,1,1)).TotalSeconds)continue;
    values[key+"Reset"]=reset;
   }
   if(n>=0&&n<=100)values[key]=n;
  }
  return values;
 }
 static readonly JavaScriptSerializer rpc=new JavaScriptSerializer();
 async Task<Map> Response(int id,int seconds,string loginId){
  var current=server;var until=DateTime.UtcNow.AddSeconds(seconds);
  while(true){
   var remaining=(int)(until-DateTime.UtcNow).TotalMilliseconds;
   if(remaining<=0)throw new TimeoutException();
   var line=current.StandardOutput.ReadLineAsync();
   if(await Task.WhenAny(line,Task.Delay(remaining))!=line)throw new TimeoutException();
   string s=await line;if(current!=server)throw new OperationCanceledException();if(s==null)throw new EndOfStreamException();
   var m=rpc.Deserialize<Map>(s);
   if(loginId!=null){
    if(Convert.ToString(Get(m,"method"))!="account/login/completed")continue;
    var param=Get(m,"params") as Map;
    if(Convert.ToString(Get(param,"loginId"))!=loginId)continue;
    if(!true.Equals(Get(param,"success")))throw new UnauthorizedAccessException();
    return param;
   }
   if(!id.Equals(Get(m,"id")))continue;
   var error=Get(m,"error");
   if(error!=null){
    var msg=rpc.Serialize(error).ToLowerInvariant();
    if(msg.Contains("429")||msg.Contains("too many"))throw new InvalidOperationException("429");
    if(msg.Contains("401")||msg.Contains("not logged in")||msg.Contains("authentication required"))throw new UnauthorizedAccessException();
    throw new IOException("provider");
   }
   return Get(m,"result") as Map;
  }
 }
 void SendRpc(object value){server.StandardInput.WriteLine(rpc.Serialize(value));server.StandardInput.Flush();}
 async Task Status(string text,Map data){
  await web.ExecuteScriptAsync("gptStatus("+rpc.Serialize(text)+","+rpc.Serialize(data)+")");
 }
 async void Fetch(bool interactive){
  if(checking)return;
  gptTimer.Stop();checking=true;int gen=generation;
  string status="Connection failed";Map data=null;bool retry=File.Exists(activeFile);
  try{
   string exe=Locate();
   if(exe==null){status="Codex missing";retry=false;return;}
   await Status(interactive?"Connecting...":"Checking...",null);
   if(gen!=generation)return;
   string home=Path.Combine(folder,"Codex");Directory.CreateDirectory(home);
   var info=new ProcessStartInfo(exe,"app-server"){WorkingDirectory=home,UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true};
   info.EnvironmentVariables["CODEX_HOME"]=home;
   server=Process.Start(info);server.BeginErrorReadLine();
   SendRpc(new{id=1,method="initialize",@params=new{clientInfo=new{name="ai_meter",title="AI Meter",version="1.0.2"}}});
   await Response(1,20,null);
   SendRpc(new{method="initialized"});
   SendRpc(new{id=2,method="account/read",@params=new{refreshToken=false}});
   var account=Get(await Response(2,20,null),"account") as Map;
   if(account==null||Convert.ToString(Get(account,"type"))!="chatgpt"){
    if(!interactive)throw new UnauthorizedAccessException();
    SendRpc(new{id=3,method="account/login/start",@params=new{type="chatgpt"}});
    var auth=await Response(3,25,null);
    var uri=new Uri((string)auth["authUrl"]);
    if(uri.Scheme!="https"||!uri.IsDefaultPort||!(uri.Host=="auth.openai.com"||uri.Host=="chatgpt.com"||uri.Host=="auth0.openai.com"))throw new IOException();
    Process.Start(new ProcessStartInfo(uri.AbsoluteUri){UseShellExecute=true});
    await Status("Waiting for sign-in",null);
    if(gen!=generation)return;
    await Response(0,240,(string)auth["loginId"]);
   }
   if(gen!=generation)return;
   if(!File.Exists(activeFile))File.WriteAllText(activeFile,"1");retry=true;
   SendRpc(new{id=4,method="account/rateLimits/read"});
   data=WindowsFor(await Response(4,30,null));
   status=data.ContainsKey("five")||data.ContainsKey("week")||data.ContainsKey("day")?"Synced":"Limits unavailable";
   delay=status=="Synced"?60:300;
  }catch(UnauthorizedAccessException){status="Sign in again";retry=false;}
  catch(TimeoutException){status="Timed out - retry";delay=Math.Min(delay*2,900);}
  catch(Exception ex){if(ex.Message=="429"){status="Rate limited";delay=900;}else{status=ex.Message=="provider"?"Limits unavailable":"Connection failed";delay=Math.Min(delay*2,900);}}
  finally{
   if(gen==generation){
    StopServer();checking=false;
    if(retry){gptTimer.Interval=delay*1000;gptTimer.Start();}
    if(!IsDisposed)Publish(status,data);
   }
  }
 }
 async void Publish(string status,Map data){try{await Status(status,data);}catch(Exception){}}
}
