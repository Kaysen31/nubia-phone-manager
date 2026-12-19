using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;
using System.Reflection;
using C=System.Runtime.InteropServices.ComTypes;
using System.Runtime.InteropServices;
public class Album:Form{
 class Pic{public string path,name;public long size;public int id;public DateTime date;public bool video;public int cat;public Bitmap image;}
 string adb,serial,tmp=Path.Combine(Path.GetTempPath(),"NubiaAlbum"+Guid.NewGuid().ToString("N"));
 List<string> staged=new List<string>();string dex; Process server; List<Pic> all=new List<Pic>();ListView list=new ListView();ImageList images=new ImageList();ComboBox type=new Picker(),sort=new Picker();TextBox search=new TextBox();Label info=new Label();Button page=new Button();int version;bool busy,loading;string last="";
 Process Run(string args,bool io=false){var p=new Process();p.StartInfo=new ProcessStartInfo(adb,"-s "+serial+" "+args){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=io,RedirectStandardInput=io};p.Start();return p;}
 void Cmd(string a){using(var p=Run(a)){if(!p.WaitForExit(30000)){p.Kill();throw new Exception("连接超时");}if(p.ExitCode!=0)throw new Exception("请连接努比亚，解锁并允许 USB 调试，再点击刷新。");}}
 string Q(string x){return "\""+x+"\"";}
 void Stop(){if(server!=null){try{server.StandardInput.WriteLine("exit");if(!server.WaitForExit(2500))server.Kill();}catch{}server.Dispose();server=null;}if(dex!=null){try{Cmd("shell rm -f "+dex);}catch{}dex=null;}}
 string Line(){var t=server.StandardOutput.ReadLineAsync();if(!t.Wait(30000))throw new Exception("手机响应超时，请刷新");return t.Result??throwError();}
 string throwError(){throw new IOException("手机连接已断开，请刷新");}
 void LoadPhone(){
 Stop();adb=Device.Adb;var target=Device.Find();if(serial!=null&&target!=serial)throw new IOException("手机已变化，请重启管理器。");serial=target;Directory.CreateDirectory(tmp);string src=Path.Combine(tmp,"album.dex");using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("album"))using(var f=File.Create(src))s.CopyTo(f);
 dex="/data/local/tmp/"+Path.GetFileName(tmp)+".dex";Cmd("push "+Q(src)+" "+dex);File.Delete(src);
 server=Run("shell -T "+Q("chmod 400 "+dex+" && CLASSPATH="+dex+" app_process /system/bin Album"),true);server.StandardInput.AutoFlush=true;
 var next=new List<Pic>();while(true){string l=Line();if(l=="READY")break;if(!l.StartsWith("F "))continue;var a=l.Split(' ');string path=Encoding.UTF8.GetString(Convert.FromBase64String(a[4]));if(path.IndexOfAny(Path.GetInvalidPathChars())>=0)continue;string n=Path.GetFileName(path);if(System.Text.RegularExpressions.Regex.IsMatch(n,@"(?i)^(con|aux|prn|nul|com[0-9¹²³]|lpt[0-9¹²³]) *[.]"))continue;if(n.IndexOfAny(Path.GetInvalidFileNameChars())>=0||n.StartsWith(".")||!Allowed(path,n))continue;
 next.Add(new Pic{cat=Category(n),path=path,name=n,id=int.Parse(a[1]),size=long.Parse(a[2]),date=DateTimeOffset.FromUnixTimeMilliseconds(long.Parse(a[3])).LocalDateTime,video=n.EndsWith(".mp4",StringComparison.OrdinalIgnoreCase)});}
 if(next.Count==0)throw new Exception("未找到相机文件，请解锁手机后刷新");all=next;}
 static int Category(string n){string e=Path.GetExtension(n).TrimStart('.').ToLowerInvariant();if(e=="mp4")return 1;if("jpg|jpeg|png|heic|webp".Split('|').Contains(e))return 2;if("apk|apks|xapk|apkm|aab".Split('|').Contains(e))return 6;if("zip|zipx|rar|7z|tar|gz|bz2|xz|tgz|tbz2|txz|zst|cab".Split('|').Contains(e))return 5;return 4;}
 static bool Allowed(string path,string n){if(!path.StartsWith("/sdcard/")||path.Contains("\\")||path.Split('/').Any(k=>k.StartsWith("."))||!path.EndsWith("/"+n,StringComparison.Ordinal))return false;
 if(Category(n)<3)return path=="/sdcard/DCIM/Camera/"+n||path=="/sdcard/DCIM/Camera/视频/"+n;
 if(!"doc|docx|docm|dot|dotx|wps|wpt|xls|xlsx|xlsm|xlsb|xlt|xltx|et|ett|csv|tsv|ppt|pptx|pptm|pps|ppsx|potx|dps|dpt|pdf|ofd|odt|ods|odp|rtf|txt|md|pages|numbers|key|vsd|vsdx|one|pub|zip|zipx|rar|7z|tar|gz|bz2|xz|tgz|tbz2|txz|zst|cab|apk|apks|xapk|apkm|aab".Split('|').Contains(Path.GetExtension(n).TrimStart('.').ToLowerInvariant()))return false;
 return path=="/sdcard/"+n||"Download|Downloads|Documents|Bluetooth|bluetooth|APK|Apks|Tencent/QQfile_recv|tencent/QQfile_recv|tencent/MicroMsg/Download|Android/media/com.tencent.mm/MicroMsg/Download|Android/media/com.tencent.mobileqq/Tencent/QQfile_recv|BaiduNetdisk|QuarkDownload".Split('|').Any(k=>path.StartsWith("/sdcard/"+k+"/",StringComparison.Ordinal));}
 Bitmap Get(Pic x){if(x.cat>=4){var m=new Bitmap(164,122);using(var g=Graphics.FromImage(m))using(var brush=new SolidBrush(x.cat==6?Red:x.cat==5?Color.FromArgb(88,78,72):Metal))using(var ft=new Font("Segoe UI",16,FontStyle.Bold))using(var tiny=new Font("Segoe UI",9)){g.Clear(list.BackColor);g.FillRectangle(brush,39,4,86,80);using(var fold=new SolidBrush(Ink))g.FillPolygon(fold,new[]{new Point(108,4),new Point(125,4),new Point(125,21)});g.FillPolygon(Brushes.Gray,new[]{new Point(108,4),new Point(108,21),new Point(125,21)});if(x.cat==4)g.FillRectangle(Brushes.Crimson,45,10,16,3);using(var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}){g.DrawString(Path.GetExtension(x.name).TrimStart('.').ToUpperInvariant(),ft,x.cat==4?Brushes.Black:Brushes.White,new RectangleF(28,10,108,74),fmt);g.DrawString(FileSize(x.size),tiny,Brushes.White,new RectangleF(0,85,164,32),fmt);}}return m;}server.StandardInput.WriteLine(x.id);string l;do{l=Line();}while(!l.StartsWith("P ")&&l!="ERR");if(l=="ERR")return null;using(var m=new MemoryStream(Convert.FromBase64String(l.Substring(2))))using(var im=Image.FromStream(m)){var b=new Bitmap(164,122);using(var g=Graphics.FromImage(b)){g.Clear(list.BackColor);float k=Math.Min(164f/im.Width,122f/im.Height);int w=(int)(im.Width*k),h=(int)(im.Height*k);g.DrawImage(im,(164-w)/2,(122-h)/2,w,h);}return b;}}
 string FileSize(long b){return b<1048576?(b/1024d).ToString("0.0")+" KB":(b/1048576d).ToString("0.0")+" MB";}
 Pic[] Selected(){return list.SelectedItems.Cast<ListViewItem>().Select(i=>(Pic)i.Tag).ToArray();}
 void Status(){if(busy)return;var a=Selected();info.Text="  "+list.Items.Count+" / "+all.Count+" 项     已选 "+a.Length+" 项   "+FileSize(a.Sum(x=>x.size))+"       Ctrl / Shift 多选   ·   Ctrl+A 全选筛选结果   ·   双击预览 / 详情   ·   拖拽默认复制";}
 async void RefreshPhone(){if(busy)return;version++;busy=true;info.Text="  正在连接手机…";try{while(loading)await Task.Delay(50);list.Items.Clear();foreach(var x in all)if(x.image!=null)x.image.Dispose();all.Clear();await Task.Run((Action)LoadPhone);busy=false;ShowPics();}catch(Exception e){info.Text=e.Message;busy=false;}}
 void ShowPics(){if(busy)return;version++;var q=all.Where(x=>(type.SelectedIndex==0||type.SelectedIndex==x.cat||(type.SelectedIndex==3&&x.cat>=4))&&x.name.IndexOf(search.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0);
 var a=sort.SelectedIndex==0?q.OrderByDescending(x=>x.date):sort.SelectedIndex==1?q.OrderByDescending(x=>x.size):q.OrderBy(x=>x.name);
 list.BeginUpdate();list.Items.Clear();images.Images.Clear();images.Images.Add(new Bitmap(164,122));foreach(var x in a){var i=new ListViewItem(x.name,0){Tag=x,ToolTipText=x.path+"\n"+x.date+"  "+FileSize(x.size)};list.Items.Add(i);if(x.image!=null){images.Images.Add(x.image);i.ImageIndex=images.Images.Count-1;}}list.EndUpdate();Status();Pump();}
 async void Pump(){if(loading||busy||list.Items.Count==0||!list.IsHandleCreated)return;loading=true;try{while(!busy){int start=0;int lo=0,hi=list.Items.Count;while(lo<hi){int mid=(lo+hi)/2;if(list.Items[mid].Bounds.Bottom<=0)lo=mid+1;else hi=mid;}start=lo;
 var item=list.Items.Cast<ListViewItem>().Skip(start).Take(160).FirstOrDefault(z=>z.ImageIndex==0&&z.Bounds.IntersectsWith(list.ClientRectangle)&&((Pic)z.Tag).image==null);
 if(item==null)break;var x=(Pic)item.Tag;int v=version;var b=await Task.Run(()=>Get(x));if(b==null)b=new Bitmap(164,122);if(v!=version||busy){b.Dispose();continue;}x.image=b;images.Images.Add(b);item.ImageIndex=images.Images.Count-1;item.ListView.Invalidate(item.Bounds);}
 }catch(Exception e){info.Text=e.Message;}finally{loading=false;}}

 string Pull(Pic x,string dir,Action<long> report){
 string p=Path.Combine(dir,".nubia-"+Guid.NewGuid().ToString("N")+".part");try{
 using(var proc=Run("pull -a "+Q(x.path)+" "+Q(p))){while(!proc.WaitForExit(200)){var f=new FileInfo(p);if(f.Exists)report(f.Length);}if(proc.ExitCode!=0||!File.Exists(p)||new FileInfo(p).Length!=x.size)throw new IOException("传输失败，已停止："+x.name);}
 File.SetLastWriteTime(p,x.date);string dest=Path.Combine(dir,x.name);int k=1;while(File.Exists(dest)||Directory.Exists(dest))dest=Path.Combine(dir,Path.GetFileNameWithoutExtension(x.name)+" ("+(k++)+")"+Path.GetExtension(x.name));File.Move(p,dest);return dest;
 }finally{if(File.Exists(p))File.Delete(p);}}

 [ComVisible(true),Guid("00000121-0000-0000-C000-000000000046"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 public interface Source{[PreserveSig]int QueryContinueDrag([MarshalAs(UnmanagedType.Bool)]bool escape,int keys);[PreserveSig]int GiveFeedback(int effect);}
 [DllImport("ole32.dll")]static extern int DoDragDrop(C.IDataObject d,Source s,int mask,out int effect);
 [ComVisible(true),ClassInterface(ClassInterfaceType.None)]
 public class Offer:C.IDataObject,Source{
 [DllImport("shell32.dll")]static extern int SHCreateStdEnumFmtEtc(int n,[In] C.FORMATETC[] f,out C.IEnumFORMATETC result);
 [DllImport("shlwapi.dll",CharSet=CharSet.Unicode)]static extern int SHCreateStreamOnFileEx(string path,uint mode,uint attr,bool create,IntPtr template,out IntPtr stream);
 [DllImport("kernel32.dll")]static extern IntPtr GlobalAlloc(int flags,UIntPtr bytes);
 [DllImport("kernel32.dll")]static extern IntPtr GlobalLock(IntPtr h);
 [DllImport("kernel32.dll")]static extern bool GlobalUnlock(IntPtr h);
 [DllImport("ole32.dll")]static extern void ReleaseStgMedium(ref C.STGMEDIUM m);
 static short F(string n){return unchecked((short)DataFormats.GetFormat(n).Id);}
 static short names=F("FileGroupDescriptorW"),content=F("FileContents"),preferred=F("Preferred DropEffect");
 public int QueryContinueDrag(bool esc,int keys){return esc?0x40101:(keys&1)==0?0x40100:0;}
 public int GiveFeedback(int effect){return 0x40102;}
 byte[] desc;Func<int,string> fetch;string[] cache;public string error;
 public Offer(string[] ns,long[] sizes,DateTime[] times,Func<int,string> get){
 fetch=get;cache=new string[ns.Length];var used=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
 using(var m=new MemoryStream())using(var w=new BinaryWriter(m)){w.Write(ns.Length);
 for(int i=0;i<ns.Length;i++){string name=ns[i];int k=1;while(!used.Add(name))name=Path.GetFileNameWithoutExtension(ns[i])+" ("+(k++)+")"+Path.GetExtension(ns[i]);
 if(name.Length>259)throw new IOException("文件名过长，请使用复制按钮");
 w.Write((uint)0x80004064);w.Write(new byte[32]);w.Write(128);w.Write(new byte[16]);w.Write(times[i].ToFileTimeUtc());w.Write((uint)(sizes[i]>>32));w.Write((uint)sizes[i]);w.Write(Encoding.Unicode.GetBytes(name.PadRight(260,'\0')));}desc=m.ToArray();}}
 public static C.FORMATETC Format(string n,int i=-1){return new C.FORMATETC{cfFormat=F(n),dwAspect=C.DVASPECT.DVASPECT_CONTENT,lindex=i,tymed=F(n)==content?C.TYMED.TYMED_ISTREAM:C.TYMED.TYMED_HGLOBAL};}
 public int QueryGetData(ref C.FORMATETC f){bool yes=f.cfFormat==content?(f.tymed&C.TYMED.TYMED_ISTREAM)!=0&&f.lindex>=-1&&f.lindex<cache.Length:(f.cfFormat==names||f.cfFormat==preferred)&&(f.tymed&C.TYMED.TYMED_HGLOBAL)!=0;return yes?0:unchecked((int)0x80040064);}
 public void GetData(ref C.FORMATETC f,out C.STGMEDIUM m){m=new C.STGMEDIUM();Marshal.ThrowExceptionForHR(QueryGetData(ref f));
 if(f.cfFormat==content){int i=Math.Max(0,f.lindex);try{if(cache[i]==null)cache[i]=fetch(i);m.tymed=C.TYMED.TYMED_ISTREAM;Marshal.ThrowExceptionForHR(SHCreateStreamOnFileEx(cache[i],32,0,false,IntPtr.Zero,out m.unionmember));}catch(Exception ex){error=ex.Message;throw new COMException(error,unchecked((int)0x80004005));}return;}
 var b=f.cfFormat==names?desc:BitConverter.GetBytes(1);m.tymed=C.TYMED.TYMED_HGLOBAL;m.unionmember=GlobalAlloc(0x42,(UIntPtr)b.Length);var ptr=GlobalLock(m.unionmember);if(ptr==IntPtr.Zero)throw new OutOfMemoryException();Marshal.Copy(b,0,ptr,b.Length);GlobalUnlock(m.unionmember);}
 public C.IEnumFORMATETC EnumFormatEtc(C.DATADIR d){if(d!=C.DATADIR.DATADIR_GET)throw new NotImplementedException();C.IEnumFORMATETC e;Marshal.ThrowExceptionForHR(SHCreateStdEnumFmtEtc(3,new[]{Format("FileGroupDescriptorW"),Format("FileContents",0),Format("Preferred DropEffect")},out e));return e;}
 public int GetCanonicalFormatEtc(ref C.FORMATETC f,out C.FORMATETC r){r=f;r.ptd=IntPtr.Zero;return 0x40130;}
 public void SetData(ref C.FORMATETC f,ref C.STGMEDIUM m,bool release){if(release)ReleaseStgMedium(ref m);}
 public void GetDataHere(ref C.FORMATETC f,ref C.STGMEDIUM m){throw new NotImplementedException();}
 public int DAdvise(ref C.FORMATETC f,C.ADVF a,C.IAdviseSink s,out int conn){conn=0;return unchecked((int)0x80040003);}
 public void DUnadvise(int c){throw new NotImplementedException();}
 public int EnumDAdvise(out C.IEnumSTATDATA e){e=null;return unchecked((int)0x80040003);}
 }
 Offer MakeOffer(Pic[] a,string dir){return new Offer(a.Select(x=>x.name).ToArray(),a.Select(x=>x.size).ToArray(),a.Select(x=>x.date).ToArray(),i=>{var file=Pull(a[i],dir,n=>{info.Text="  拖拽复制   "+(i+1)+" / "+a.Length+"    "+FileSize(n)+" / "+FileSize(a[i].size);info.Refresh();});staged.Add(file);return file;});}
 void DragFiles(){var a=Selected();if(busy||a.Length==0)return;busy=true;try{string dir=Directory.CreateDirectory(Path.Combine(tmp,Guid.NewGuid().ToString("N"))).FullName;var offer=MakeOffer(a,dir);int effect;info.Text="  松开鼠标复制到目标文件夹，手机原件保留";int hr=DoDragDrop(offer,offer,1,out effect);Marshal.ThrowExceptionForHR(hr);info.Text=offer.error??(effect==1?"  已交给资源管理器复制，手机原件保留":"  拖拽已取消");}catch(Exception e){info.Text=e.Message;}finally{busy=false;}}
 string Sh(string p){return "'"+p.Replace("'","'\\''")+"'";}
 void VerifiedRemove(Pic x,string dest){
 if(!Allowed(x.path,x.name))throw new IOException("来源路径不符");
 using(var f=new FileStream(dest,FileMode.Open,FileAccess.Read,FileShare.Read))using(var sha=System.Security.Cryptography.SHA256.Create()){
 if(f.Length!=x.size||x.size==0)throw new IOException("大小异常，手机原件保留");
 string hash=BitConverter.ToString(sha.ComputeHash(f)).Replace("-","").ToLowerInvariant();
 string path=Sh(x.path);
 string command="p="+path+"; test -f \"$p\" && test ! -L \"$p\" && h=$(sha256sum < \"$p\") && test \"${h:0:64}\" = "+hash+" && { rm \"$p\"; for i in 1 2 3 4 5 6; do sleep 0.5; if test -d \"${p%/*}\" && test ! -e \"$p\"; then echo MOVED; break; fi; done; }";
 using(var p=Run("shell "+Q(command.Replace("\"","\\\"")),true)){string result=p.StandardOutput.ReadToEnd();p.WaitForExit();if(p.ExitCode!=0||result.Trim()!="MOVED")throw new IOException("移动未确认，电脑副本已保留，请检查手机原件："+x.name);}
 }}
 async void Export(string mode){var sel=Selected();if(busy||sel.Length==0)return;string dir;if(mode=="save"||mode=="move"){using(var d=new FolderBrowserDialog{Description=mode=="move"?"移动到电脑":"复制到电脑",SelectedPath=last}){if(d.ShowDialog()!=DialogResult.OK)return;dir=last=d.SelectedPath;}}else{dir=Path.Combine(tmp,Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);}
 if(mode=="move"&&MessageBox.Show(this,"将 "+sel.Length+" 个原件移动到 "+dir+" ？\n逐个校验成功后，将直接删除手机对应原件，不进入回收站。","移动原件",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 busy=true;list.Enabled=false;long done=0,total=sel.Sum(x=>x.size);var files=new List<string>();var watch=Stopwatch.StartNew();
 try{foreach(var pic in sel){string prefix="  "+(files.Count+1)+" / "+sel.Length+"   "+pic.name;info.Text=prefix+"   正在读取原件…";long start=done;
 var dest=await Task.Run(()=>Pull(pic,dir,n=>{double rate=(start+n)/Math.Max(0.1,watch.Elapsed.TotalSeconds);string t=prefix+"   "+((start+n)*100/Math.Max(1,total))+"%   "+FileSize((long)rate)+"/s   剩余约 "+(int)((total-start-n)/Math.Max(1,rate))+" 秒";BeginInvoke((Action)(()=>info.Text=t));}));if(mode=="open")staged.Add(dest);if(mode=="move"){info.Text="  正在校验并移动 "+pic.name;await Task.Run(()=>VerifiedRemove(pic,dest));all.Remove(pic);if(pic.image!=null)pic.image.Dispose();}files.Add(dest);done+=pic.size;}
 list.Enabled=true;if(mode=="open"){Process.Start(new ProcessStartInfo(files[0]){UseShellExecute=true});info.Text="  已用默认程序打开原件";}else info.Text=(mode=="move"?"  已移动 ":"  已复制 ")+files.Count+" 项   "+FileSize(done)+"   →   "+dir;
 }catch(Exception e){info.Text=e.Message;MessageBox.Show(this,e.Message);}finally{list.Enabled=true;busy=false;if(mode=="move")ShowPics();}}

 static Color Ink=Color.FromArgb(22,21,22),Metal=Color.FromArgb(215,211,203),Red=Color.FromArgb(205,17,39),Skin=Color.FromArgb(38,36,36);
 class Picker:ComboBox{
 protected override void WndProc(ref Message m){base.WndProc(ref m);if((m.Msg==15||((m.Msg==791||m.Msg==792)&&m.WParam!=IntPtr.Zero))&&IsHandleCreated){using(var g=m.Msg==15?CreateGraphics():Graphics.FromHdc(m.WParam))using(var pen=new Pen(Focused?Red:Color.FromArgb(96,92,92))){using(var fill=new SolidBrush(Skin))g.FillRectangle(fill,ClientRectangle);g.DrawRectangle(pen,0,0,Width-1,Height-1);TextRenderer.DrawText(g,Text,Font,new Rectangle(9,0,Width-28,Height),Color.WhiteSmoke,TextFormatFlags.Left|TextFormatFlags.VerticalCenter);int x=Width-16,y=Height/2;g.DrawLines(Pens.WhiteSmoke,new[]{new Point(x-4,y-2),new Point(x,y+2),new Point(x+4,y-2)});}}}}
 class Strip:Panel{public Strip(){DoubleBuffered=true;ResizeRedraw=true;}}
 class MenuColors:ProfessionalColorTable{
 public override Color MenuItemSelected{get{return Color.FromArgb(83,35,41);}}
 public override Color MenuItemBorder{get{return Red;}}
 public override Color ToolStripDropDownBackground{get{return Skin;}}
 public override Color MenuBorder{get{return Color.DimGray;}}
 }

 [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h,int a,ref int v,int len);
 [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr h,int m,IntPtr w,IntPtr l);
 void Dress(){
 var header=new Strip{Height=84,Dock=DockStyle.Top};
 header.Paint+=(s,e)=>{var g=e.Graphics;int w=header.Width;
 using(var pen=new Pen(Color.FromArgb(21,255,255,255)))using(var grd=new System.Drawing.Drawing2D.LinearGradientBrush(header.ClientRectangle,Metal,Ink,0f)){
 grd.InterpolationColors=new System.Drawing.Drawing2D.ColorBlend{Positions=new float[]{0,.24f,.50f,.78f,1},Colors=new Color[]{Color.FromArgb(171,168,163),Color.FromArgb(238,234,227),Color.FromArgb(195,192,187),Color.FromArgb(234,231,225),Color.FromArgb(185,181,175)}};g.FillRectangle(grd,header.ClientRectangle);
 var rng=new Random(13);for(int j=0;j<1500;j++){int x=rng.Next(w),y=rng.Next(83);g.DrawLine(pen,x,y,x+rng.Next(120),y);}
 g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;g.FillRectangle(Brushes.Black,34,25,90,37);g.FillEllipse(Brushes.Crimson,65,29,29,29);g.DrawEllipse(Pens.White,69,33,21,21);
 using(var f=new Font("Microsoft YaHei UI",13,FontStyle.Bold,GraphicsUnit.Point))using(var z=new Font("Segoe UI",11,FontStyle.Bold))using(var t=new Font("Segoe UI",8,FontStyle.Regular)){
 g.DrawString("手机管理器",f,Brushes.Black,152,29);g.DrawString("USB  /  2.3",z,Brushes.Black,w-311,18);g.DrawString("COMMUNITY EDITION",t,Brushes.Black,w-310,45);}
 g.FillEllipse(Brushes.Black,w-96,15,54,54);g.DrawEllipse(Pens.Crimson,w-90,21,42,42);}};
 Controls.Add(header);
 var rng2=new Random(16);var grain=new Bitmap(144,144);for(int y=0;y<144;y++)for(int x=0;x<144;x++){int v=rng2.Next(30,47);grain.SetPixel(x,y,Color.FromArgb(v,v-2,v-2));}
 info.BackgroundImage=grain;info.ForeColor=Metal;
 foreach(var box in new[]{type,sort}){box.FlatStyle=FlatStyle.Flat;box.BackColor=Skin;box.ForeColor=Color.WhiteSmoke;box.DrawMode=DrawMode.OwnerDrawFixed;box.ItemHeight=25;box.DrawItem+=(s,e)=>{if(e.Index<0)return;bool on=(e.State&DrawItemState.Selected)!=0;using(var brush=new SolidBrush(on?Color.FromArgb(78,36,40):Skin)){e.Graphics.FillRectangle(brush,e.Bounds);TextRenderer.DrawText(e.Graphics,box.Items[e.Index].ToString(),Font,e.Bounds,Color.WhiteSmoke,TextFormatFlags.VerticalCenter|TextFormatFlags.Left);}};}
 search.BackColor=Skin;search.ForeColor=Color.WhiteSmoke;search.BorderStyle=BorderStyle.FixedSingle;search.Margin=new Padding(4,6,10,0);
 list.HandleCreated+=(s,e)=>SendMessage(list.Handle,0x1035,IntPtr.Zero,(IntPtr)((182<<16)|198));list.OwnerDraw=true;list.DrawItem+=(s,e)=>{var g=e.Graphics;var r=e.Bounds;var item=e.Item;var pic=(Pic)item.Tag;r=new Rectangle(r.Left+4,r.Top+1,r.Width-8,Math.Min(177,r.Height));var icon=new Rectangle(r.Left+(r.Width-164)/2,r.Top+3,164,122);var text=new Rectangle(r.Left+4,r.Top+127,r.Width-8,41);
 using(var bg=new SolidBrush(item.Selected?Color.FromArgb(73,33,37):Ink))g.FillRectangle(bg,r);
 if(pic.image!=null)g.DrawImageUnscaled(pic.image,icon.Left,icon.Top);
 if(item.Selected){using(var p=new Pen(Red,2))g.DrawRectangle(p,r.Left+1,r.Top+1,r.Width-3,r.Height-3);using(var rb=new SolidBrush(Red))g.FillEllipse(rb,r.Right-24,r.Top+5,18,18);g.DrawString("✓",Font,Brushes.White,r.Right-22,r.Top+5);}
 TextRenderer.DrawText(g,item.Text,Font,text,Color.WhiteSmoke,TextFormatFlags.HorizontalCenter|TextFormatFlags.WordBreak|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);};
 Shown+=(s,e)=>{int v=1;DwmSetWindowAttribute(Handle,20,ref v,4);};
 }
 Button Btn(string n,Action a){var b=new Button{Text=n,AutoSize=true,Height=34,FlatStyle=FlatStyle.Flat,ForeColor=Color.White,BackColor=n.StartsWith("复制")?Red:Color.FromArgb(55,52,52)};b.FlatAppearance.BorderSize=0;b.FlatAppearance.MouseOverBackColor=n.StartsWith("复制")?Color.Crimson:Color.FromArgb(81,77,76);b.Click+=(s,e)=>a();return b;}
 Album(){Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);Text="努比亚手机管理器  2.3  /  非官方";Width=1230;Height=830;MinimumSize=new Size(960,520);StartPosition=FormStartPosition.CenterScreen;Font=new Font("Microsoft YaHei UI",9);BackColor=Skin;ForeColor=Color.White;
 var bar=new FlowLayoutPanel{Dock=DockStyle.Top,Height=58,Padding=new Padding(10,9,0,0),AutoScroll=true};type.DropDownStyle=sort.DropDownStyle=ComboBoxStyle.DropDownList;type.Items.AddRange(new string[]{"全部文件","视频","照片","文件","　办公文档","　压缩包","　安装包"});sort.Items.AddRange(new string[]{"日期 ↓","大小 ↓","文件名 ↑"});type.SelectedIndex=0;sort.SelectedIndex=0;
 search.Width=155;bar.Controls.AddRange(new Control[]{Btn("刷新",RefreshPhone),type,sort,new Label{Text="搜索",AutoSize=true,Padding=new Padding(4,5,0,0)},search,Btn("全选",SelectAll),Btn("复制到…",()=>Export("save")),Btn("移动到…",()=>Export("move")),Btn("打开导出目录",()=>{if(Directory.Exists(last))Process.Start("explorer.exe",Q(last));})});
 images.ImageSize=new Size(164,122);images.ColorDepth=ColorDepth.Depth32Bit;list.LargeImageList=images;list.View=View.LargeIcon;list.MultiSelect=true;list.Dock=DockStyle.Fill;list.BackColor=Ink;list.ForeColor=Color.White;list.ShowItemToolTips=true;list.HideSelection=false;list.BorderStyle=BorderStyle.None;
 info.Dock=DockStyle.Bottom;info.Height=44;info.TextAlign=ContentAlignment.MiddleLeft;Controls.Add(list);Controls.Add(info);Controls.Add(bar);bar.BackgroundImage=info.BackgroundImage;Dress();bar.BackgroundImage=info.BackgroundImage;
 type.SelectedIndexChanged+=(s,e)=>ShowPics();sort.SelectedIndexChanged+=(s,e)=>ShowPics();search.TextChanged+=(s,e)=>ShowPics();list.SelectedIndexChanged+=(s,e)=>Status();list.KeyDown+=(s,e)=>{if(e.Control&&e.KeyCode==Keys.A){SelectAll();e.SuppressKeyPress=true;}};list.ItemDrag+=(s,e)=>{if(e.Button==MouseButtons.Left)DragFiles();};list.DoubleClick+=(s,e)=>{var a=Selected();if(a.Length==1){var x=a[0];if(x.cat<3)Export("open");else MessageBox.Show(this,x.path+"\n"+FileSize(x.size)+"    "+x.date+"\n\n可拖拽复制，或使用右键菜单复制、移动。","文件信息");}};
 var menu=new ContextMenuStrip{ShowImageMargin=false,ForeColor=Color.WhiteSmoke,BackColor=Skin,Renderer=new ToolStripProfessionalRenderer(new MenuColors())};menu.Items.Add("移动到电脑…",null,(s,e)=>Export("move"));menu.Items.Add("复制到电脑…",null,(s,e)=>Export("save"));menu.Items.Add("复制文件名",null,(s,e)=>{if(Selected().Length>0)Clipboard.SetText(string.Join("\r\n",Selected().Select(x=>x.name)));});list.ContextMenuStrip=menu;
 var timer=new Timer{Interval=350};timer.Tick+=(s,e)=>Pump();Shown+=(s,e)=>{timer.Start();RefreshPhone();};FormClosing+=(s,e)=>{if(busy){e.Cancel=true;info.Text="  请等待本次操作完成再关闭";return;}timer.Stop();busy=true;Stop();try{foreach(var f in staged)File.Delete(f);foreach(var d in Directory.GetDirectories(tmp))Directory.Delete(d);Directory.Delete(tmp);}catch{}};}
 void SelectAll(){if(busy)return;busy=true;list.BeginUpdate();foreach(ListViewItem i in list.Items)i.Selected=true;list.EndUpdate();busy=false;Status();}

}

