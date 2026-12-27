using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Drawing;
using System.Diagnostics;
using Microsoft.Win32;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;
[assembly:AssemblyVersion("1.0.2.0")]
class Launcher{
 internal static string sdk=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),@"Microsoft Office\root\Office16\ADDINS\Microsoft Power Query for Excel Integrated\bin");
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode)]static extern bool SetDllDirectory(string path);
 [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
 [STAThread] static int Main(string[] args){
 SetProcessDPIAware();
 Application.EnableVisualStyles();
 string local=AppDomain.CurrentDomain.BaseDirectory;
 if(File.Exists(Path.Combine(local,"Microsoft.Web.WebView2.WinForms.dll")))sdk=local;
 SetDllDirectory(sdk);
 AppDomain.CurrentDomain.AssemblyResolve+=(s,e)=>{
 string n=new AssemblyName(e.Name).Name;
 return n.StartsWith("Microsoft.Web.WebView2.")?Assembly.LoadFrom(Path.Combine(sdk,n+".dll")):null;};
 bool test=args.Length>0&&args[0]=="--test";
 try{Run(test);return Environment.ExitCode;}catch(Exception e){if(test)File.WriteAllText("error.log",e.ToString());else Process.Start(Path.Combine(local,"index.html"));return 1;}
 }
 [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
 static void Run(bool test){Application.Run(new PanelHost(test));}
}
partial class PanelHost:Form{
 WebView2 web=new WebView2();
 bool hide=false,minimize=true,test,closing;
 string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AI Meter","1.1");
 string file;
 NotifyIcon tray=new NotifyIcon();
 const string run=@"Software\Microsoft\Windows\CurrentVersion\Run";
 string[] sites={"https://chatgpt.com/codex/settings/usage","https://claude.ai/settings/usage","https://gemini.google.com/"};
 public PanelHost(bool check){
 test=check;if(test){Opacity=0;folder=Path.Combine(Path.GetTempPath(),"AIMeterTest11");Environment.ExitCode=2;}
 Directory.CreateDirectory(folder);file=Path.Combine(folder,"preferences.json");
 Text="AI Meter 1.0.2";StartPosition=FormStartPosition.Manual;BackColor=Color.FromArgb(14,18,25);ClientSize=new Size(430,720);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
 web.Dock=DockStyle.Fill;Controls.Add(web);
 tray.Text=Text;Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);tray.Icon=Icon;tray.Visible=!test;
 tray.Click+=(s,e)=>{Show();WindowState=FormWindowState.Normal;Activate();};
 var menu=new ContextMenu();menu.MenuItems.Add("Exit",(s,e)=>{closing=true;Close();});tray.ContextMenu=menu;
 FormClosing+=(s,e)=>{if(!closing&&!test&&hide&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;if(minimize)WindowState=FormWindowState.Minimized;else Hide();}};
 FormClosed+=(s,e)=>tray.Dispose();
 Shown+=Setup;
 }
 async void Setup(object sender,EventArgs args){
 try{
 var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(folder,"WebView"));
 await web.EnsureCoreWebView2Async(env);
 var core=web.CoreWebView2;
 core.Settings.AreDevToolsEnabled=false;core.Settings.AreDefaultContextMenusEnabled=false;
 core.Settings.IsZoomControlEnabled=false;
 core.NavigationStarting+=(s,e)=>{if(e.Uri!="about:blank"&&!e.Uri.StartsWith("data:text/html"))e.Cancel=true;};
 core.NewWindowRequested+=(s,e)=>e.Handled=true;
 core.WebMessageReceived+=MessageFromPage;
 using(var reader=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("index.html")))core.NavigateToString(reader.ReadToEnd());
 }catch(Exception e){Fail(e);}
 }
 void Fail(Exception e){if(test){File.WriteAllText("error.log",e.ToString());Environment.ExitCode=1;}else{MessageBox.Show("Opening the browser version. "+e.Message);Process.Start(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"index.html"));}closing=true;Close();}
 async void MessageFromPage(object sender,CoreWebView2WebMessageReceivedEventArgs e){
 try{
 var msg=e.TryGetWebMessageAsString();
 if(msg=="ready"){
 bool start=false;try{using(var key=Registry.CurrentUser.OpenSubKey(run)){start=key!=null&&Convert.ToString(key.GetValue("AI Meter"))=="\""+Application.ExecutablePath+"\"";}}catch(System.Security.SecurityException){}
 string value=File.Exists(file)?File.ReadAllText(file):"";
 string b64=Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(value));
 await web.ExecuteScriptAsync("init(atob('"+b64+"'),"+(start?"true":"false")+")");
 await web.ExecuteScriptAsync("displays("+DisplayList()+")");
 if(!test){WatchDisplays();await web.ExecuteScriptAsync("claudeState("+(File.Exists(sessionFile)?"true":"false")+")");await web.ExecuteScriptAsync("syncStatus("+(File.Exists(enabled)?"true":"false")+")");SetupRefresh();StartGpt();}
 if(test){
 if(Environment.GetEnvironmentVariable("AI_METER_PROBE")=="1"){
  var binary=Locate();if(binary==null)throw new Exception("No Codex binary");
  var home=Path.Combine(folder,Guid.NewGuid().ToString("N"));Directory.CreateDirectory(home);
  var info=new ProcessStartInfo(binary,"app-server"){WorkingDirectory=home,UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true};
  info.EnvironmentVariables["CODEX_HOME"]=home;
  server=Process.Start(info);server.BeginErrorReadLine();
  SendRpc(new{id=1,method="initialize",@params=new{clientInfo=new{name="ai_meter",title="AI Meter",version="1.0.2"}}});
  await Response(1,5,null);SendRpc(new{method="initialized"});
  SendRpc(new{id=2,method="account/read",@params=new{refreshToken=false}});
  await Response(2,5,null);
  SendRpc(new{id=3,method="account/login/start",@params=new{type="chatgpt"}});
  var auth=await Response(3,5,null);
  if(!new Uri((string)auth["authUrl"]).IsAbsoluteUri||auth["loginId"]==null)throw new Exception("No auth URL");
  StopServer();
 }
 foreach(var screen in Screen.AllScreens){
  display=screen.DeviceName;
  if(Work(true)!=screen.WorkingArea||Work(false)!=Screen.PrimaryScreen.WorkingArea)throw new Exception("Display mismatch");
  for(int side=0;side<3;side++){
   var bounds=Place(Work(true),new Size(420,60),side);
   if(!screen.WorkingArea.Contains(bounds))throw new Exception("Outside work area");
   Location=bounds.Location;
   if(Screen.FromPoint(Location).DeviceName!=display)throw new Exception("Incorrect target display");
  }
 }
 display="offline";if(Work(true)!=Screen.PrimaryScreen.WorkingArea)throw new Exception("Missing monitor fallback");
 display="";
 if(Place(new Rectangle(-1920,0,1920,1040),new Size(420,60),0).Location!=new Point(-428,972))throw new Exception("Monitor position");
 var parsed=WindowsFor(rpc.Deserialize<System.Collections.Generic.Dictionary<string,object>>("{\"rateLimits\":{\"primary\":{\"windowDurationMins\":300,\"usedPercent\":0},\"secondary\":{\"windowDurationMins\":10080,\"usedPercent\":73}}}"));
 if(!0d.Equals(parsed["five"])||!73d.Equals(parsed["week"])||parsed.ContainsKey("day"))throw new Exception("Mapping failed");
 string result=await web.ExecuteScriptAsync(@"(()=>{try{
 const check=x=>{if(!x)throw Error('check failed')};
 check($('img.brandmark').src.startsWith('data:image/png;base64,')&&$('link[rel=icon]').href.startsWith('data:image/png;base64,'));
 check(all('.provider').length===3&&all('.appunit').length===3&&all('.seg').length===5);
 check(all('.percent').every(e=>e.firstChild.nodeValue==='—'));
 check(all('.provider').every(x=>x.hidden)&&all('.appunit').every(x=>x.hidden));
 check($('#monitor').options.length>=2);
 displays([{id:'second',width:1600,height:900,primary:false}]);
 $('#monitor').value='second';$('#monitor').onchange();check(state.monitor==='second');
 displays([]);check($('#monitor').value===''&&state.monitor==='second');
 syncStatus(true);
 check(receiveGemini(JSON.stringify({five:0,week:54,at:Date.now()})));
 check(state.data[2].five===0&&state.data[2].week===54);
 check(!receiveGemini(JSON.stringify({week:-1,at:Date.now()})));
 gptStatus('Synced',{five:0,week:73});
 check($('.provider .percent').firstChild.nodeValue==='0%'&&all('.provider .percent')[1].firstChild.nodeValue==='73%');
 gptStatus('Synced',{five:15,fiveReset:1});
 check($('.provider .percent').firstChild.nodeValue.charCodeAt(0)===8212);
 gptStatus('Connection failed',null);
 check(state.data[0].failed&&$('.provider .status').textContent==='Connection failed');
 gptStatus('Sign in again',null);check($('.provider').hidden&&$('.appunit').hidden);
 claudeState(true);check(receiveClaude(JSON.stringify({week:63,five:20,at:Date.now()})));
 check(!all('.provider')[1].hidden&&!all('.appunit')[1].hidden);
 syncStatus(false);check(all('.provider')[2].hidden&&all('.appunit')[2].hidden);
 for(const tab of all('.nav button'))tab.click();
 for(let mode=0;mode<3;mode++){state.seg[0]=mode;compact(true);check($('#strip').offsetWidth>100);compact(false)}
 check(all('.provider')[1].querySelector('.percent').firstChild.nodeValue==='20%');
 claudeState(false);check(!mini&&$('#mini').disabled&&!$('#empty').hidden);
 accounts();check($('dialog').open&&all('#accounts .row').length===3);$('#done').click();
 return 'ok'}catch(err){return err.stack}})()");
 if(result!="\"ok\"")throw new Exception(result);
 Environment.ExitCode=0;Close();}
 }
 else if(msg.StartsWith("display"))display=msg.Substring(7);
 else if(msg=="claudeOn"&&!test)ClaudeConnect(true);
 else if(msg=="claudeOff"&&!test)ClaudeConnect(false);
 else if(msg=="enable"&&!test)Configure(true);
 else if(msg=="disable"&&!test)Configure(false);
 else if(msg.StartsWith("interval")){refresh.Interval=new[]{10000,30000,60000}[int.Parse(msg.Substring(8))];}
 else if(msg=="login0"&&!test)Fetch(true);
 else if(msg=="disconnectGPT"&&!test)Disconnect();
 else if(msg.StartsWith("login")&&!test){int i=int.Parse(msg.Substring(5));Process.Start(new ProcessStartInfo(sites[i]){UseShellExecute=true});}
 else if(msg.StartsWith("save")&&!test)File.WriteAllText(file,msg.Substring(4));
 else if(msg.StartsWith("startup")&&!test){
 try{using(var key=Registry.CurrentUser.CreateSubKey(run)){if(msg=="startup1")key.SetValue("AI Meter","\""+Application.ExecutablePath+"\"");else key.DeleteValue("AI Meter",false);}}catch(UnauthorizedAccessException){MessageBox.Show("Windows denied the startup change.");var rollback=web.ExecuteScriptAsync("state.toggle[0]=!state.toggle[0];save()");}catch(System.Security.SecurityException){MessageBox.Show("Windows denied the startup change.");var rollback=web.ExecuteScriptAsync("state.toggle[0]=!state.toggle[0];save()");}}
 else if(msg.StartsWith("layout")){
 var a=Array.ConvertAll(msg.Substring(6).Split(','),int.Parse);
 bool mini=a[0]==1;hide=a[4]==0;minimize=a[5]==1;
 var r=Work(mini);float z;using(var g=CreateGraphics())z=g.DpiX/96f;
 if(TopMost!=mini){TopMost=mini;FormBorderStyle=mini?FormBorderStyle.None:FormBorderStyle.FixedSingle;}
 ClientSize=new Size((int)Math.Ceiling(z*a[1]),Math.Min(r.Height-65,(int)Math.Ceiling(z*a[2])));
 Location=Place(r,Size,a[3]).Location;
 }
 }catch(Exception ex){Fail(ex);}
 }
}






