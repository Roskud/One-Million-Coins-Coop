using System;
using System.IO;
using System.Linq;
using System.IO.Compression;
using System.Reflection;
using System.Windows.Forms;
using System.Collections.Generic;
using Microsoft.Win32;
class Setup {
 const string game="One Million Coins",title="БРИГАДА 0.5.0   •   by Roskud";
 static bool Valid(string p){return File.Exists(Path.Combine(p,game+".exe"))&&File.Exists(Path.Combine(p,game+"_Data","Managed","Assembly-CSharp.dll"));}
 static void Install(string p){
 if(!Valid(p))throw new Exception("Выберите папку One Million Coins с игрой.");
 foreach(var proc in System.Diagnostics.Process.GetProcessesByName(game)){
 using(proc){if(String.Equals(Path.GetFullPath(Path.Combine(p,game+".exe")),proc.MainModule.FileName,StringComparison.OrdinalIgnoreCase))throw new Exception("Закройте игру и повторите установку.");}}
 var created=new List<string>();var backups=new Dictionary<string,string>();var moved=new List<string>();
 using(var z=new ZipArchive(Assembly.GetExecutingAssembly().GetManifestResourceStream("data.zip"))){
 var files=z.Entries.Where(x=>x.Name.Length>0).ToArray();
 foreach(var e in files){
 var dest=Path.Combine(p,e.FullName);
 if(!File.Exists(dest))continue;
 using(var ms=new MemoryStream()){
 using(var s=e.Open())s.CopyTo(ms);
 if(ms.ToArray().SequenceEqual(File.ReadAllBytes(dest)))continue;}
 if(e.Name=="OMCCoop.dll"||e.Name=="VaultCrew44.dll"||e.FullName.Replace('/','\\').StartsWith("Brigada-Notices\\")||e.Name.StartsWith("Brigada-")){backups[dest]=dest+"."+Guid.NewGuid().ToString("N")+".bak";}
 else throw new Exception("Обнаружен другой файл. Установка отменена без изменений.\n"+dest);
 }
 try{
 foreach(var pair in backups){File.Move(pair.Key,pair.Value);moved.Add(pair.Key);}
 foreach(var e in files){
 var dest=Path.Combine(p,e.FullName);
 if(File.Exists(dest))continue;
 Directory.CreateDirectory(Path.GetDirectoryName(dest));
 using(var f=new FileStream(dest,FileMode.CreateNew)){created.Add(dest);using(var s=e.Open())s.CopyTo(f);}
 }
 }catch{foreach(var f in created)File.Delete(f);foreach(var orig in moved)File.Move(backups[orig],orig);throw;}
 }}
 [STAThread] static int Main(string[] args){
 Application.EnableVisualStyles();
 try{
 
 
 if(args.Length==2&&args[0]=="--install"){Install(args[1]);return 0;}var steam=(string)Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath","");
 var path=Path.Combine(steam??"","steamapps","common",game);
 using(var dlg=new FolderBrowserDialog()){
 dlg.Description="Выберите папку One Million Coins в Steam";
 dlg.ShowNewFolderButton=false;
 if(Valid(path))dlg.SelectedPath=path;
 if(!Valid(path)||MessageBox.Show("Установить мод сюда?\n"+path+"\nНет — выбрать другую папку.",title,MessageBoxButtons.YesNo)!=DialogResult.Yes){
 if(dlg.ShowDialog()!=DialogResult.OK)return 0;path=dlg.SelectedPath;}
 if(MessageBox.Show("Установить мод «Бригада 0.5.0» сюда?\n"+path+"\n\nВсем игрокам нужна версия 0.5.0. Перед игрой сохраните копию прогресса. При подключении вы принимаете прогресс хоста, навыки и достижения объединяются. Рейтинг забега отключается.",title,MessageBoxButtons.OKCancel)!=DialogResult.OK)return 0;
 Install(path);MessageBox.Show("Готово! Запустите игру через Steam. На одном уровне нажмите F9 → Создать и пригласить через Steam.\nИнструкция в папке игры — Brigada-0.5.0.txt",title);return 0;}
 }catch(Exception ex){if(args.Length==0)MessageBox.Show(ex.Message,title);return 1;}
 }}

