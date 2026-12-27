using System;
using System.IO;
using Microsoft.Win32;
using System.Diagnostics;
using System.Windows.Forms;
using System.Web.Script.Serialization;
partial class PanelHost {
 const string regPath=@"Software\Google\Chrome\NativeMessagingHosts\local.aimeter.gemini";
 Timer refresh=new Timer{Interval=10000};
 string sent="";
 string enabled{get{return Path.Combine(folder,"enabled");}}
 string snapshot{get{return Path.Combine(folder,"gemini.json");}}
 string manifest{get{return Path.Combine(folder,"gemini-host.json");}}
 async void Sync(object sender,EventArgs e){
  try{
   ClaudeUpdate();
   if(!File.Exists(enabled)||!File.Exists(snapshot))return;
   var text=File.ReadAllText(snapshot);
   if(text==sent)return;
   var js=new JavaScriptSerializer();
   if(await web.ExecuteScriptAsync("receiveGemini("+js.Serialize(text)+")")=="true")sent=text;
  }catch(IOException){}catch(ObjectDisposedException){}catch(InvalidOperationException){}
 }
 void SetupRefresh(){
  refresh.Tick+=Sync;
  FormClosed+=(s,e)=>refresh.Dispose();
  if(File.Exists(enabled)||File.Exists(sessionFile)){refresh.Start();Sync(null,null);}
 }
 async void Configure(bool on){
  try{
   if(on){
    var baseDir=AppDomain.CurrentDomain.BaseDirectory;
    var bridge=Path.Combine(baseDir,"Bridge.exe");
    var ext=Path.Combine(baseDir,"extension");
    if(!File.Exists(bridge)||!Directory.Exists(ext))throw new IOException("Extract the entire ZIP before setup.");
    if(MessageBox.Show("Enable the local Gemini connection for Chrome and Edge? This registers AI Meter for this Windows user. Load the extension folder once in your browser. Only labeled percentages and observation times are saved.","AI Meter",MessageBoxButtons.OKCancel)!=DialogResult.OK)return;
    var obj=new {name="local.aimeter.gemini",description="AI Meter Gemini usage",type="stdio",path=bridge,allowed_origins=new[]{"chrome-extension://oddpcfobhfcjaaghepbfdicphkbcoolf/"}};
    File.WriteAllText(manifest,new JavaScriptSerializer().Serialize(obj));
    using(var key=Registry.CurrentUser.CreateSubKey(regPath))key.SetValue("",manifest);
    File.WriteAllText(enabled,"1");refresh.Start();
    Process.Start(new ProcessStartInfo(ext){UseShellExecute=true});
   }else{
    if(!File.Exists(sessionFile))refresh.Stop();File.Delete(enabled);File.Delete(snapshot);sent="";
    if(Convert.ToString(Registry.GetValue(@"HKEY_CURRENT_USER\"+regPath,"",null))==manifest)Registry.CurrentUser.DeleteSubKey(regPath,false);
   }
   await web.ExecuteScriptAsync("syncStatus("+(on?"true":"false")+")");
  }catch(Exception ex){MessageBox.Show(ex.Message,"AI Meter setup");}
 }
}
