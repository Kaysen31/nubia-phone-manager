import java.io.*;
import java.util.ArrayList;
import android.media.*;
import android.graphics.*;
import android.util.Base64;
public class Album{
 static ArrayList<File> all=new ArrayList<>();
 static Bitmap frame(File f)throws Exception{
 if(f.getName().toLowerCase().endsWith(".mp4")){
 MediaMetadataRetriever r=new MediaMetadataRetriever();
 try{r.setDataSource(new MediaDataSource(){RandomAccessFile a=new RandomAccessFile(f,"r");public synchronized int readAt(long p,byte[] buf,int off,int len)throws IOException{a.seek(p);return a.read(buf,off,len);}public long getSize()throws IOException{return a.length();}public void close()throws IOException{a.close();}});
 return r.getScaledFrameAtTime(1000000,2,340,340);}finally{r.release();}}
 BitmapFactory.Options o=new BitmapFactory.Options();o.inJustDecodeBounds=true;BitmapFactory.decodeFile(f.getPath(),o);o.inJustDecodeBounds=false;o.inSampleSize=1;while(Math.max(o.outWidth,o.outHeight)/o.inSampleSize>600)o.inSampleSize*=2;
 return BitmapFactory.decodeFile(f.getPath(),o);}
 static void scan(File dir,int depth){
 File[] files=dir.listFiles();if(files==null)return;
 for(File f:files){String n=f.getName();if(n.startsWith("."))continue;
 if(f.isDirectory()){if(depth>0)scan(f,depth-1);continue;}
 if(!f.isFile()||!n.toLowerCase(java.util.Locale.ROOT).matches(".*[.](doc|docx|docm|dot|dotx|wps|wpt|xls|xlsx|xlsm|xlsb|xlt|xltx|et|ett|csv|tsv|ppt|pptx|pptm|pps|ppsx|potx|dps|dpt|pdf|ofd|odt|ods|odp|rtf|txt|md|pages|numbers|key|vsd|vsdx|one|pub|zip|zipx|rar|7z|tar|gz|bz2|xz|tgz|tbz2|txz|zst|cab|apk|apks|xapk|apkm|aab)"))continue;
 System.out.println("F "+all.size()+" "+f.length()+" "+f.lastModified()+" "+Base64.encodeToString(f.getPath().getBytes(java.nio.charset.StandardCharsets.UTF_8),2));all.add(f);
 }}
 public static void main(String[] args)throws Exception{
 for(String sub:new String[]{"","/视频"}){File[] fs=new File("/sdcard/DCIM/Camera"+sub).listFiles();if(fs==null)continue;for(File f:fs){
 String n=f.getName();if(n.startsWith(".")||!f.isFile()||!n.toLowerCase().matches(".*[.](mp4|jpg|jpeg|png|heic|webp)"))continue;
 System.out.println("F "+all.size()+" "+f.length()+" "+f.lastModified()+" "+Base64.encodeToString(f.getPath().getBytes(java.nio.charset.StandardCharsets.UTF_8),2));all.add(f);}}
 scan(new File("/sdcard"),0);for(String sub:"Download,Downloads,Documents,Bluetooth,bluetooth,APK,Apks,Tencent/QQfile_recv,tencent/QQfile_recv,tencent/MicroMsg/Download,Android/media/com.tencent.mm/MicroMsg/Download,Android/media/com.tencent.mobileqq/Tencent/QQfile_recv,BaiduNetdisk,QuarkDownload".split(","))scan(new File("/sdcard/"+sub),20);
 System.out.println("READY");System.out.flush();BufferedReader br=new BufferedReader(new InputStreamReader(System.in));String s;
 while((s=br.readLine())!=null){if(s.equals("exit"))break;try{Bitmap b=frame(all.get(Integer.parseInt(s)));ByteArrayOutputStream buf=new ByteArrayOutputStream();b.compress(Bitmap.CompressFormat.JPEG,82,buf);b.recycle();System.out.println("P "+Base64.encodeToString(buf.toByteArray(),2));}catch(Throwable t){System.out.println("ERR");}System.out.flush();}
 }}
