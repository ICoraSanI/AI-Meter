using System;
using System.IO;
using System.Web.Script.Serialization;
using Map=System.Collections.Generic.Dictionary<string,object>;
partial class Bridge {
 static object Field(Map m,string k){object o;return m!=null&&m.TryGetValue(k,out o)?o:null;}
 static int Claude(string id){
  try{
#if TEST
   string dir=Environment.CurrentDirectory;
#else
   string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AI Meter","1.1");
#endif
   string session=Path.Combine(dir,"claude-session");
   if(!File.Exists(session)||File.ReadAllText(session)!=id)return 0;
   var js=new JavaScriptSerializer();
   var input=js.Deserialize<Map>(Console.In.ReadToEnd());
   var limits=Field(input,"rate_limits") as Map;
   var data=new Map();
   long now=(long)(DateTime.UtcNow-new DateTime(1970,1,1)).TotalMilliseconds;
   foreach(string key in new[]{"five_hour","seven_day"}){
    string slot=key=="five_hour"?"five":"week";
    var w=Field(limits,key) as Map;
    object p=Field(w,"used_percentage");
    if(!(p is int||p is decimal||p is double))continue;
    double n=Convert.ToDouble(p);if(!(n>=0&&n<=100))continue;
    long reset;
    if(long.TryParse(Convert.ToString(Field(w,"resets_at")),out reset)){
     if(reset<=now/1000)continue;
     data[slot+"Reset"]=reset;
    }
    data[slot]=n;
   }
   if(data.Count==0){Console.WriteLine("AI Meter | Waiting for Claude limits");return 0;}
   data["at"]=now;
   string path=Path.Combine(dir,"claude-limits.json"),tmp=path+Guid.NewGuid().ToString("N");
   File.WriteAllText(tmp,js.Serialize(data));
   if(File.ReadAllText(session)!=id){File.Delete(tmp);return 0;}
   if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
   Console.WriteLine("AI Meter | Usage synced");return 0;
  }catch{return 1;}
 }
}
