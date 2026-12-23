using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
class Tests {
 [STAThread] static void Main(){
 var tmp=Directory.CreateDirectory(Path.Combine(Environment.CurrentDirectory,"test-"+Guid.NewGuid())).FullName;
 string root=Path.Combine(tmp,@"ZaloData\media");
 string dir=Path.Combine(root,@"1234567890123456\ZaloDownloads");
 Directory.CreateDirectory(dir);
 Directory.CreateDirectory(Path.Combine(root,"temp"));
 string a=Path.Combine(dir,"a.jpg"),b=Path.Combine(dir,"b.mp4"),c=Path.Combine(dir,"data.db"),d=Path.Combine(root,@"temp\keep"),e=Path.Combine(dir,"new");
 foreach(var path in new[]{a,b,c,d}) File.WriteAllText(path,"xyz");
 var m=new Media(tmp);m.Scan();
 if(m.groups.Count!=1||m.groups[0].Size!=6)throw new Exception("size");
 File.AppendAllText(b,"change");File.WriteAllText(e,"new");
 if(m.groups[0].Files.Count(f=>m.DeleteScanned(f))!=1||File.Exists(a)||new[]{b,c,d,e}.Any(x=>!File.Exists(x)))throw new Exception("delete");
 Console.WriteLine("PASS");
 var fake=new ZaloSession(Path.Combine(Environment.CurrentDirectory,"CleanerDummy.exe"));
 fake.Start(false);
 System.Threading.Thread.Sleep(250);
 if(!fake.Active())throw new Exception("start");
 fake.Stop();
 if(fake.Active())throw new Exception("stop");
 fake.Start(false);
 System.Threading.Thread.Sleep(250);
 if(!fake.Active())throw new Exception("restart");
 fake.Stop();
 Console.WriteLine("Restart PASS");
 Application.EnableVisualStyles();
 var form=new Cleaner();
 form.Opacity=0;form.Show();
 var list=form.Controls.OfType<ListView>().Single();
 for(int i=0;i<1200&&!list.Enabled;i++){Application.DoEvents();System.Threading.Thread.Sleep(25);}
 foreach(ListViewItem row in list.Items)Console.WriteLine(row.SubItems[2].Text+" "+row.SubItems[3].Text);
 if(list.Items.Count>0)list.Items[0].Checked=true;
 var bmp=new Bitmap(form.Width,form.Height);form.DrawToBitmap(bmp,new Rectangle(0,0,bmp.Width,bmp.Height));bmp.Save("preview.png");
 form.Dispose();
 }
}


