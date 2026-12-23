using System.Drawing.Drawing2D;using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
[assembly:System.Reflection.AssemblyTitle("Zalo Cleaner")]
[assembly:System.Reflection.AssemblyCompany("Dương Nguyễn")]
[assembly:System.Reflection.AssemblyVersion("1.1.1.0")]

class Group {
 public string Id,Name;
 public List<FileInfo> Files=new List<FileInfo>();
 public long Size {get{return Files.Sum(f=>f.Length);}}
}
class Media {
 readonly string root;
 public Media(string app){
  if(string.IsNullOrWhiteSpace(app)||!Path.IsPathRooted(app))throw new IOException("Không xác định được AppData.");
  root=Path.Combine(app,@"ZaloData\media");
 }
 public int skipped;
 public List<Group> groups=new List<Group>();
 static bool Plain(FileSystemInfo f){
  return (f.Attributes & (FileAttributes.ReparsePoint|FileAttributes.System))==0;
 }
 static bool Numeric(string s){return s.Length>=10 && s.All(c=>c>='0'&&c<='9');}
 static bool Allowed(FileInfo f){
  return Plain(f) && !System.Text.RegularExpressions.Regex.IsMatch(f.Name,@"\.(db[0-9]*|sqlite[0-9]*|ldb|mdb)(-.*)?$|\.(exe|dll|ini|json|config|dat|key|log|bat|cmd|ps1|lnk)$",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
 }
 static bool CleanPath(DirectoryInfo d){
  for(;d.Parent!=null;d=d.Parent) if(!Plain(d))return false;
  return true;
 }
 FileSystemInfo[] Read(DirectoryInfo d){
  try{return d.GetFileSystemInfos();}
  catch(IOException){skipped++;}
  catch(UnauthorizedAccessException){skipped++;}
  return new FileSystemInfo[0];
 }
 void Add(Group g,FileInfo f){
  try{if(Allowed(f)){long length=f.Length;g.Files.Add(f);}else skipped++;}
  catch(IOException){skipped++;}
  catch(UnauthorizedAccessException){skipped++;}
 }
 public void Scan(){
  var dir=new DirectoryInfo(root);
  if(!dir.Exists)throw new IOException(@"Không tìm thấy hoặc không thể đọc %AppData%\ZaloData\media.");
  if(!CleanPath(dir))throw new IOException("Đường dẫn có liên kết hoặc thư mục hệ thống. Đã dừng để bảo vệ dữ liệu.");
  foreach(var id in dir.GetDirectories()){
   if(!Numeric(id.Name))continue;
   if(!Plain(id)){skipped++;continue;}
   var direct=new Group{Id=id.Name,Name="Tệp ở cấp gốc"};
   foreach(var entry in Read(id)){
    if(entry is FileInfo){Add(direct,(FileInfo)entry);continue;}
    var group=new Group{Id=id.Name,Name=entry.Name};
    var dirs=new Stack<DirectoryInfo>();
    dirs.Push((DirectoryInfo)entry);
    while(dirs.Count>0){
     var d=dirs.Pop();
     if(!Plain(d)){skipped++;continue;}
     foreach(var child in Read(d)){
      if(child is DirectoryInfo)dirs.Push((DirectoryInfo)child);
      else Add(group,(FileInfo)child);
     }
    }
    if(group.Files.Count>0)groups.Add(group);
   }
   if(direct.Files.Count>0)groups.Add(direct);
  }
 }
 public bool DeleteScanned(FileInfo original){
  try{
   var f=new FileInfo(original.FullName);
   if(!f.FullName.StartsWith(root+"\\",StringComparison.OrdinalIgnoreCase) ||
      !Numeric(f.FullName.Substring(root.Length+1).Split('\\')[0]) ||
      !CleanPath(f.Directory)||!f.Exists||!Allowed(f)||f.Length!=original.Length||
      f.LastWriteTimeUtc!=original.LastWriteTimeUtc||f.CreationTimeUtc!=original.CreationTimeUtc)return false;
   f.Delete();return true;
  }catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
 }
}


class Gloss:Button {
 public bool Trash;
 bool over,down;
 public Gloss(){DoubleBuffered=true;FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;}
 protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);over=true;Invalidate();}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);over=down=false;Invalidate();}
 protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);down=e.Button==MouseButtons.Left;Invalidate();}
 protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);down=false;Invalidate();}
 static GraphicsPath Round(float y){
  var p=new GraphicsPath();p.AddArc(2,y,24,24,180,90);p.AddArc(144,y,24,24,270,90);
  p.AddArc(144,y+19,24,24,0,90);p.AddArc(2,y+19,24,24,90,90);p.CloseFigure();return p;
 }
 protected override void OnPaint(PaintEventArgs e){
  var g=e.Graphics;g.Clear(Color.White);g.SmoothingMode=SmoothingMode.AntiAlias;
  g.ScaleTransform(Width/170f,Height/50f);
  int y=down?4:1;
  using(var shadow=Round(5))using(var s=new SolidBrush(Color.FromArgb(38,20,95,199)))g.FillPath(s,shadow);
  using(var face=Round(y))
  using(var fill=new LinearGradientBrush(new Rectangle(0,y,170,44),
   !Enabled?Color.FromArgb(156,192,224):down?Color.RoyalBlue:over?Color.DeepSkyBlue:Color.FromArgb(34,161,255),
   !Enabled?Color.FromArgb(103,144,187):down?Color.MidnightBlue:over?Color.FromArgb(5,99,225):Color.FromArgb(9,73,197),90f))
  using(var shine=new LinearGradientBrush(new Rectangle(0,y,170,21),Color.FromArgb(110,255,255,255),Color.FromArgb(8,255,255,255),90f)){
   g.FillPath(fill,face);g.SetClip(face);g.FillRectangle(shine,2,y+1,166,19);g.ResetClip();
   if(Focused&&ShowFocusCues)g.DrawPath(Pens.Navy,face);
  }
  float tw=g.MeasureString(Text,Font).Width;
  g.TranslateTransform((170-tw-27)/2,y+21);
  using(var pen=new Pen(Color.White,1.9f)){
   pen.StartCap=pen.EndCap=LineCap.Round;
   if(Trash){
    g.DrawLines(pen,new Point[]{new Point(3,-4),new Point(4,8),new Point(15,8),new Point(16,-4)});
    g.DrawLine(pen,1,-6,18,-6);g.DrawLine(pen,7,-9,12,-9);
    g.DrawLine(pen,8,-2,8,4);g.DrawLine(pen,11,-2,11,4);
   }else{
    g.DrawArc(pen,1,-8,16,16,5,300);g.DrawLines(pen,new Point[]{new Point(11,-5),new Point(16,-5),new Point(16,-10)});
   }
  }
  g.DrawString(Text,Font,Brushes.White,27,-g.MeasureString(Text,Font).Height/2);
 }
}

class ZaloSession {
 readonly string folder,exe,name;
 readonly string[] names;
 readonly int session=Process.GetCurrentProcess().SessionId;
 public ZaloSession(string path=null){
  exe=path??Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"Programs\Zalo\Zalo.exe");
  folder=Path.GetDirectoryName(exe)+"\\";
  name=Path.GetFileNameWithoutExtension(exe);
  names=path==null?new[]{"Zalo","ZaloCall","ZaloCap","ZaloAttest"}:new[]{name};
 }
 Process[] Find(string n){
  return Process.GetProcessesByName(n).Where(p=>{try{return p.SessionId==session&&!p.HasExited;}catch(InvalidOperationException){return false;}}).ToArray();
 }
 public bool Active(){
  foreach(var n in names){
   var ps=Find(n);foreach(var p in ps)p.Dispose();if(ps.Length>0)return true;
  }return false;
 }
 bool Known(Process p){
  try{return p.MainModule.FileName.StartsWith(folder,StringComparison.OrdinalIgnoreCase);}
  catch(InvalidOperationException){return false;}catch(System.ComponentModel.Win32Exception){return false;}
 }
 public void Stop(){
  if(!File.Exists(exe))throw new IOException("Không tìm thấy Zalo tại "+exe+". Đã dừng trước khi xóa.");
  foreach(var p in Find(name))using(p)if(Known(p))try{p.CloseMainWindow();}catch(InvalidOperationException){}
  for(int i=0;i<30&&Active();i++)System.Threading.Thread.Sleep(100);
  for(int round=0;round<5&&Active();round++){
   foreach(var n in names)foreach(var p in Find(n))using(p){
    if(!Known(p))continue;
    try{p.Kill();}catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}
   }
   System.Threading.Thread.Sleep(500);
  }
  if(Active())throw new IOException("Zalo vẫn chạy ngầm. Đã dừng trước khi xóa.");
 }
 public void Start(bool checkWindow=true){
  if(Find(name).Length==0)
   using(var p=Process.Start(new ProcessStartInfo(exe){WorkingDirectory=folder,UseShellExecute=false,WindowStyle=ProcessWindowStyle.Normal})){}
  if(!checkWindow)return;
  for(int i=0;i<60;i++){
   foreach(var p in Find(name))using(p)if(Known(p)&&p.MainWindowHandle!=IntPtr.Zero){
    ShowWindowAsync(p.MainWindowHandle,9);SetForegroundWindow(p.MainWindowHandle);return;
   }
   System.Threading.Thread.Sleep(200);
  }
  throw new IOException("Chưa thấy cửa sổ Zalo. Hãy kiểm tra khay hệ thống.");
 }
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool ShowWindowAsync(IntPtr h,int cmd);
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
}

class Cleaner:Form {
 Color blue=Color.FromArgb(14,95,211),ink=Color.FromArgb(19,42,75);
 ListView list=new ListView();
 Label total,detail,status,selected;
 Button scan,remove;
 Media media;
 bool busy;
 const string warning="Khi xóa, các tệp trong hội nhóm và nội dung đa phương tiện của tin nhắn có thể mất trên máy tính. Bản đã lưu trên điện thoại vẫn còn. Hãy kiểm tra điện thoại hoặc sao lưu trước khi xóa.";
 Label Lab(string t,int x,int y,int w,int h,float size,bool bold){
  var l=new Label{Text=t,Bounds=new Rectangle(x,y,w,h),Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),ForeColor=ink,TextAlign=ContentAlignment.MiddleLeft};
  Controls.Add(l);return l;
 }
 Button Btn(string t,int x,int y,Color c){
  var b=new Gloss{Trash=y>100,Text=t,Bounds=new Rectangle(x-12,y-3,170,50),BackColor=c,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,Font=new Font("Segoe UI",10,FontStyle.Bold)};
  b.FlatAppearance.BorderSize=0;Controls.Add(b);return b;
 }
 static string Format(long n){
  double v=n;int i=0;while(v>=1024&&i<4){v/=1024;i++;}
  return v.ToString("0.##")+" "+new[]{"B","KB","MB","GB","TB"}[i];
 }
 Group[] Chosen(){return list.CheckedItems.Cast<ListViewItem>().Select(r=>(Group)r.Tag).ToArray();}
 void UpdateChoice(){
  var gs=Chosen();
  selected.Text="Đã chọn   "+Format(gs.Sum(g=>g.Size))+"   •   "+gs.Sum(g=>g.Files.Count).ToString("N0")+" tệp";
  remove.Enabled=!busy&&gs.Length>0;
 }
 void SetBusy(bool value){
  busy=value;scan.Enabled=list.Enabled=!value;UseWaitCursor=value;UpdateChoice();
 }
 public Cleaner(){
  Font=new Font("Segoe UI",10);Text="Zalo Cleaner";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  ClientSize=new Size(760,606);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;BackColor=Color.White;
  Controls.Add(new PictureBox{Image=Icon.ToBitmap(),SizeMode=PictureBoxSizeMode.Zoom,Bounds=new Rectangle(26,24,46,46)});
  Lab(Text,84,26,360,42,19,true);
  scan=Btn("Quét lại",574,26,blue);
  total=Lab("",28,94,704,54,23,true);total.BackColor=Color.FromArgb(233,244,255);total.ForeColor=blue;
  detail=Lab("",28,148,704,34,10,false);detail.BackColor=total.BackColor;
  Lab("Chọn thư mục có tệp muốn xóa",28,190,704,34,11,true);
  list.Bounds=new Rectangle(28,228,704,154);list.View=View.Details;list.CheckBoxes=true;list.FullRowSelect=true;list.HeaderStyle=ColumnHeaderStyle.Nonclickable;
  list.Columns.Add("Thư mục",215);list.Columns.Add("Mã thư mục",211);list.Columns.Add("Số tệp",105,HorizontalAlignment.Right);list.Columns.Add("Dung lượng",140,HorizontalAlignment.Right);
  Controls.Add(list);
  status=Lab("",28,384,710,32,9,false);status.ForeColor=Color.SlateGray;
  var warn=Lab(warning,28,420,704,78,10,false);warn.Padding=new Padding(12,0,12,0);warn.BackColor=Color.FromArgb(255,246,224);warn.ForeColor=Color.FromArgb(127,68,6);
  selected=Lab("",28,506,514,44,11,true);
  remove=Btn("Xóa mục chọn",574,508,blue);
  var footer=Lab("Tác giả: Dương Nguyễn - Email: Caimon2011@gmail.com",0,564,760,42,9,false);
  footer.TextAlign=ContentAlignment.MiddleCenter;footer.ForeColor=Color.SlateGray;footer.BackColor=Color.FromArgb(245,248,252);
  list.ItemChecked+=(s,e)=>UpdateChoice();
  scan.Click+=(s,e)=>RefreshScan();remove.Click+=(s,e)=>ClearFiles();
  FormClosing+=(s,e)=>e.Cancel=busy&&e.CloseReason==CloseReason.UserClosing;
  remove.Enabled=scan.Enabled=list.Enabled=false; Shown+=(s,e)=>RefreshScan();
  AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
 }
 async void RefreshScan(){
  list.Items.Clear();SetBusy(true);total.Text="  Đang quét…";detail.Text=status.Text="";
  try{
   media=new Media(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));
   await Task.Run(()=>media.Scan());
   foreach(var g in media.groups.OrderByDescending(a=>a.Size))
    list.Items.Add(new ListViewItem(new[]{g.Name,g.Id,g.Files.Count.ToString("N0"),Format(g.Size)}){Tag=g});
   total.Text="  "+Format(media.groups.Sum(a=>a.Size));
   detail.Text="     "+media.groups.Sum(a=>a.Files.Count).ToString("N0")+" tệp trong thư mục mã số  •  Có thể bao gồm tệp cá nhân";
   status.Text=(list.Items.Count==0?"Không tìm thấy tệp phù hợp.":"Chỉ xóa tệp đã quét trong các mục được chọn.")+"  Bỏ qua "+media.skipped+" mục.";
  }catch(Exception ex){total.Text="  Chưa quét được";detail.Text="    "+ex.Message;}
  finally{SetBusy(false);}
 }
 async void ClearFiles(){
  var gs=Chosen();if(gs.Length==0||busy)return;
  var files=gs.SelectMany(g=>g.Files).ToArray();
  if(MessageBox.Show(this,"Xóa vĩnh viễn "+files.Length.ToString("N0")+" tệp ("+Format(gs.Sum(g=>g.Size))+") trong "+gs.Length+" mục đã chọn?\n\n"+warning+"\n\nZalo sẽ tự đóng, kể cả tiến trình chạy ngầm, rồi mở lại. Hãy kết thúc cuộc gọi và lưu công việc trước khi tiếp tục.\n\nTệp không qua Thùng rác. Bạn đồng ý xóa?",Text,MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
  var app=new ZaloSession();
  int count=0;long bytes=0;string note="";
  SetBusy(true);
  try{
   status.Text="Đang thoát Zalo…";
   await Task.Run(()=>app.Stop());
   status.Text="Đang xóa các tệp đã chọn…";
   await Task.Run(()=>{
    var clock=Stopwatch.StartNew();
    for(int i=0;i<files.Length;i++){
     if(i==0||clock.ElapsedMilliseconds>=200){
      if(app.Active())throw new IOException("Zalo đã chạy lại. Đã dừng xóa.");
      clock.Restart();
     }
     if(media.DeleteScanned(files[i])){count++;bytes+=files[i].Length;}
    }
   });
  }catch(Exception ex){note="\n"+ex.Message;}
  status.Text="Đang mở lại Zalo…";
  try{await Task.Run(()=>app.Start());}catch(Exception ex){note+="\n"+ex.Message;}
  MessageBox.Show(this,"Đã xóa "+count.ToString("N0")+" tệp ("+Format(bytes)+").\nChưa xóa "+(files.Length-count)+" tệp."+note,Text);
  RefreshScan();
 }
 [STAThread] static void Main(){Application.EnableVisualStyles();Application.Run(new Cleaner());}
}




