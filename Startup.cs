using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Reflection;
using System.IO;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
class Manager{
 static Form app;
 static Panel shield;
 static bool test,done;
 
 static Timer timer;
 static string root=AppDomain.CurrentDomain.BaseDirectory;
 static string profile=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NubiaPhoneManagerCommunity","Opening");
 static byte[] Read(string id){using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(id))using(var m=new MemoryStream()){s.CopyTo(m);return m.ToArray();}}
 static void Log(string msg){if(test)File.AppendAllText(Path.Combine(root,"verify.log"),DateTime.Now.ToString("HH:mm:ss.fff")+" "+msg+Environment.NewLine);}
 static T Field<T>(string key){return (T)app.GetType().GetField(key,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public).GetValue(app);}
 static void Stats(string msg){Log(msg+" total="+Field<ListView>("list").Items.Count+" images="+Field<ImageList>("images").Images.Count);}
 static void Finish(){
 if(done)return;done=true;timer.Stop();
 app.Controls.Remove(shield);shield.Dispose();app.KeyPreview=false;app.Activate();Field<ListView>("list").Focus();Stats("manager");Log(Field<Label>("info").Text);
 if(test)Task.Delay(1300).ContinueWith(_=>app.BeginInvoke((Action)(()=>{Stats("post");app.Close();})));
 }
 static void Dismiss(){if(!done&&!app.IsDisposed)app.BeginInvoke((Action)Finish);}
 static void Timeout(int ms){timer.Stop();timer.Interval=ms;timer.Start();}
 static string CurrentView(){
 var b=app.ClientSize;if(b.Width<1||b.Height<1)return "";
 using(var bmp=new Bitmap(b.Width,b.Height))using(var g=Graphics.FromImage(bmp))using(var m=new MemoryStream()){
 g.Clear(app.BackColor);
 foreach(Control ctl in app.Controls){if(ctl==shield||!ctl.Visible||ctl.Width<1||ctl.Height<1)continue;
 using(var layer=new Bitmap(ctl.Width,ctl.Height)){ctl.DrawToBitmap(layer,new Rectangle(Point.Empty,layer.Size));g.DrawImageUnscaled(layer,ctl.Left,ctl.Top);}}
 bmp.Save(m,ImageFormat.Png);Log("in-memory frame "+m.Length);return "data:image/png;base64,"+Convert.ToBase64String(m.ToArray());}
 }
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]static extern IntPtr LoadLibrary(string path);
 static string cache;
 static void Dependencies(){
 cache=Path.Combine(profile,"1.0.2535.41");Directory.CreateDirectory(cache);
 string native=Path.Combine(cache,"WebView2Loader.dll");var bytes=Read("loader");
 if(!File.Exists(native)||!System.Linq.Enumerable.SequenceEqual(File.ReadAllBytes(native),bytes)){File.WriteAllBytes(native,bytes);}
 if(LoadLibrary(native)==IntPtr.Zero)throw new Exception("WebView2 loader");
 AppDomain.CurrentDomain.AssemblyResolve+=(s,e)=>{var n=new AssemblyName(e.Name).Name;if(n=="Microsoft.Web.WebView2.Core"||n=="Microsoft.Web.WebView2.WinForms")return Assembly.Load(Read(n));return null;};
 }
 static async void StartIntro(){
 try{
 var w=new WebView2{DefaultBackgroundColor=Color.Black,Dock=DockStyle.Fill,AllowExternalDrop=false};shield.Controls.Add(w);
 Log("start");var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(profile,"WebData"));
 if(done||shield.IsDisposed)return;
 await w.EnsureCoreWebView2Async(env);if(done||shield.IsDisposed)return;
 Log("initialized");var core=w.CoreWebView2;core.Settings.AreDefaultContextMenusEnabled=false;core.Settings.AreDevToolsEnabled=false;core.Settings.IsZoomControlEnabled=false;core.Settings.AreBrowserAcceleratorKeysEnabled=false;core.Settings.IsStatusBarEnabled=false;
 core.NewWindowRequested+=(s,e)=>e.Handled=true;
 core.NavigationStarting+=(s,e)=>{Log("nav "+e.Uri.Substring(0,Math.Min(25,e.Uri.Length)));if(e.Uri!="about:blank"&&!e.Uri.StartsWith("data:text/html"))e.Cancel=true;};
 core.NavigationCompleted+=async(s,e)=>{if(test){Log("loaded "+e.IsSuccess+" "+e.WebErrorStatus);Log(await core.ExecuteScriptAsync("JSON.stringify([typeof draw,document.title,document.body.clientWidth,typeof window.chrome.webview])"));}};core.ProcessFailed+=(s,e)=>Dismiss();
 core.WebMessageReceived+=async(s,e)=>{try{
 if(done)return;string msg=e.TryGetWebMessageAsString();Stats(msg);if(test&&msg=="gate")Log("overlay="+shield.Bounds+" front="+(app.Controls.GetChildIndex(shield)==0)+" active="+w.Visible);
 if(msg=="running")Timeout(18000);
 if(msg=="gate"){timer.Stop();if(test){await Task.Delay(550);Log(await core.ExecuteScriptAsync("JSON.stringify([frame,phase,getComputedStyle(enter,'::before').animationName])"));await core.ExecuteScriptAsync("enter.click()");}}
 if(msg=="prepare"){Timeout(5000);try{core.PostWebMessageAsString(CurrentView());}catch(Exception err){Log(err.Message);core.PostWebMessageAsString("");}}
 if(msg=="done"){if(test)Log(await core.ExecuteScriptAsync("JSON.stringify([phase,real&&real.naturalWidth])"));Dismiss();}
 }catch(Exception err){Log(err.ToString());Dismiss();}};
 core.NavigateToString(System.Text.Encoding.UTF8.GetString(Read("intro")));w.Focus();
 }catch(Exception e){Log(e.ToString());Dismiss();}
 }
 [STAThread]static void Main(string[] args){
 test=args.Length>0&&args[0]=="--intro-check";if(test){profile=Path.Combine(root,"qa");Environment.SetEnvironmentVariable("NPM_ADB","disabled");}
 Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
 var asm=Assembly.Load(Read("manager"));app=(Form)Activator.CreateInstance(asm.GetType("Album"),true);
 app.Text="努比亚手机管理器  2.3   /    非官方";
 shield=new Panel{BackColor=Color.Black,Bounds=app.ClientRectangle,Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right};
 app.Controls.Add(shield);shield.BringToFront();app.KeyPreview=true;app.Resize+=(s,e)=>{if(!done&&app.WindowState!=FormWindowState.Minimized)shield.Bounds=app.ClientRectangle;};
 app.KeyDown+=(s,e)=>{if(!done&&e.KeyCode==Keys.Escape){e.Handled=true;Dismiss();}};
 timer=new Timer();timer.Tick+=(s,e)=>{Log("fallback");Dismiss();};
 app.Shown+=(s,e)=>{shield.Bounds=app.ClientRectangle;Timeout(12000);try{Dependencies();StartIntro();}catch(Exception err){Log(err.ToString());Dismiss();}};
 Application.Run(app);
 }
}

