using System;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
partial class PanelHost {
 string claudeFile{get{return Path.Combine(folder,"claude-limits.json");}}
 string sessionFile{get{return Path.Combine(folder,"claude-session");}}
 string previous="";
 async void ClaudeConnect(bool on){
  try{
   if(!on){
    File.Delete(sessionFile);File.Delete(claudeFile);previous="";
    if(!File.Exists(enabled))refresh.Stop();
   }else{
    string helper=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Bridge.exe").Replace('\\','/');
    if(!File.Exists(helper)||helper.IndexOfAny(new[]{'$','%','!','\x60','"'})>=0)throw new IOException("Extract the full ZIP to a simple folder name.");
    string id=Guid.NewGuid().ToString("N");
    string config=Path.Combine(folder,"claude-settings.json");
    File.WriteAllText(config,rpc.Serialize(new{statusLine=new{type="command",command="\""+helper+"\" --claude "+id}}));
    string cli=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"Microsoft\WinGet\Links\claude.exe");
    if(!File.Exists(cli))cli="claude.exe";
    var cmd=new ProcessStartInfo(cli,"--settings \""+config+"\""){UseShellExecute=true,WorkingDirectory=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)};
    File.WriteAllText(sessionFile,id);File.Delete(claudeFile);previous="";
    try{Process.Start(cmd);}catch{File.Delete(sessionFile);throw;}
    refresh.Start();
   }
   await web.ExecuteScriptAsync("claudeState("+(on?"true":"false")+")");
  }catch(Exception ex){MessageBox.Show("Could not change the Claude Code connection. "+ex.Message);}
 }
 async void ClaudeUpdate(){
  try{
   if(!File.Exists(sessionFile)||!File.Exists(claudeFile))return;
   var text=File.ReadAllText(claudeFile);
   if(text==previous)return;
   if(await web.ExecuteScriptAsync("receiveClaude("+rpc.Serialize(text)+")")=="true")previous=text;
  }catch(IOException){}catch(ObjectDisposedException){}catch(InvalidOperationException){}
 }
}
