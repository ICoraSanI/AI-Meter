using System;
using System.IO;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using System.Text;
[assembly:System.Reflection.AssemblyVersion("1.0.2.0")]
partial class Bridge {
 static int Main(string[] args){
  if(args.Length==2&&args[0]=="--claude")return Claude(args[1]);
  if(args.Length<1||args[0]!="chrome-extension://oddpcfobhfcjaaghepbfdicphkbcoolf/")return 1;
  try{
#if TEST
   string dir=Environment.CurrentDirectory;
#else
   string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AI Meter","1.1");
#endif
   if(!File.Exists(Path.Combine(dir,"enabled")))return 2;
   var reader=new BinaryReader(Console.OpenStandardInput());
   int length=reader.ReadInt32();if(length<2||length>256)return 3;
   var json=new JavaScriptSerializer();
   var data=json.Deserialize<Dictionary<string,object>>(Encoding.UTF8.GetString(reader.ReadBytes(length)));
   if(data.Count==0)return 4;
   foreach(var entry in data){
    if(entry.Key!="day"&&entry.Key!="five"&&entry.Key!="week")return 5;
    if(!(entry.Value is int||entry.Value is decimal||entry.Value is double))return 6;
    double n=Convert.ToDouble(entry.Value);if(!(n>=0&&n<=100))return 7;
   }
   data["at"]=(long)(DateTime.UtcNow-new DateTime(1970,1,1)).TotalMilliseconds;
   string path=Path.Combine(dir,"gemini.json");
   string tmp=path+Guid.NewGuid().ToString("N");
   File.WriteAllText(tmp,json.Serialize(data));
   if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
   var writer=new BinaryWriter(Console.OpenStandardOutput());
   byte[] reply=Encoding.UTF8.GetBytes("{\"ok\":true}");writer.Write(reply.Length);writer.Write(reply);writer.Flush();return 0;
  }catch{return 8;}
 }
}


