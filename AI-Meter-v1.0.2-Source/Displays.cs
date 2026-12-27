using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;
partial class PanelHost {
 string display="";
 static Rectangle Place(Rectangle r,Size s,int position){
  int x=position==1?r.Left+(r.Width-s.Width)/2:position==2?r.Left+8:r.Right-s.Width-8;
  return new Rectangle(Math.Max(r.Left,x),Math.Max(r.Top,r.Bottom-s.Height-8),s.Width,s.Height);
 }
 string DisplayList(){
  var list=Screen.AllScreens.OrderBy(s=>s.DeviceName).Select(s=>new{id=s.DeviceName,width=s.Bounds.Width,height=s.Bounds.Height,primary=s.Primary}).ToArray();
  return rpc.Serialize(list);
 }
 void WatchDisplays(){
  SystemEvents.DisplaySettingsChanged+=DisplayChanged;
  FormClosed+=(s,e)=>SystemEvents.DisplaySettingsChanged-=DisplayChanged;
 }
 void DisplayChanged(object sender,EventArgs args){
  if(IsDisposed||!IsHandleCreated)return;
  BeginInvoke(new Action(async delegate{
   if(!IsDisposed)await web.ExecuteScriptAsync("displays("+DisplayList()+")");
  }));
 }
 Rectangle Work(bool mini){
  var screens=Screen.AllScreens;
  var target=mini?screens.FirstOrDefault(s=>s.DeviceName==display):null;
  return (target??Screen.PrimaryScreen).WorkingArea;
 }
}
