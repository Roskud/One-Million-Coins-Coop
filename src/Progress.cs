using System;
using System.IO;
using System.Reflection;
using Steamworks;
using GoldDigger;
using UnityEngine;

public static class TeamProgress {
 const BindingFlags flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 static T Read<T>(object p,string s){return (T)p.GetType().GetField(s,flags).GetValue(p);}
 
 static void Tell(object p,string msg){p.GetType().GetMethod("Toast",flags).Invoke(p,new object[]{msg});}
 static string Level(GameProgressManager g){return g.Level==null?"":g.Level.id??"";}
 static bool Scoped(byte kind){return (kind>=2&&kind<=13)||kind==16||kind==19;}
 public static byte[] Wrap(byte[] payload){
 if(payload.Length==0||!Scoped(payload[0]))return payload;
 var g=GameProgressManager.Instance;
 using(var ms=new MemoryStream())using(var w=new BinaryWriter(ms)){
 w.Write(payload[0]);w.Write(g?g.CompletedVaults:-1);w.Write(g?Level(g):"");w.Write(payload,1,payload.Length-1);return ms.ToArray();}}
 public static bool Receive(object p,byte[] buf,ref int count,CSteamID from){
 if(count<=0||count>buf.Length)return true;
 if(Scoped(buf[0])){
 if(count<6)return true;
 var current=GameProgressManager.Instance;if(!current)return true;
 using(var rd=new BinaryReader(new MemoryStream(buf,0,count))){
 byte kind=rd.ReadByte();int vault=rd.ReadInt32();string scene=rd.ReadString();
 if(scene!=Level(current)){
 if(kind==2&&from==Read<CSteamID>(p,"_host")){
 if(!Read<bool>(p,"_levelMismatch"))Tell(p,"У хоста другой уровень. Перейди на тот же уровень.");
 p.GetType().GetField("_clientSynced",flags).SetValue(p,false);
 p.GetType().GetField("_levelMismatch",flags).SetValue(p,true);
 p.GetType().GetField("_status",flags).SetValue(p,"Кооператив приостановлен: разные уровни");
 }
 return true;}
 if(kind!=2&&kind!=3&&vault!=current.CompletedVaults)return true;
 int pos=(int)rd.BaseStream.Position;Buffer.BlockCopy(buf,pos,buf,1,count-pos);count-=pos-1;
 if(kind==19){
 var self=Read<CSteamID>(p,"_self");
 bool ready=!Read<bool>(p,"_levelMismatch") && (self==Read<CSteamID>(p,"_host")||Read<bool>(p,"_clientSynced"));
 TeamAwards.Receive(Read<CSteamID>(p,"_lobby"),self,from,ready,buf,count);
 return true;}}
 return false;}
 return buf[0]>16;}
 static int pending,runAtCredit;
 static GameProgressManager owner;
 static readonly MethodInfo setter=typeof(GameProgressManager).GetProperty("Money").GetSetMethod(true);
 static readonly FieldInfo changed=typeof(GameProgressManager).GetField("ProgressChanged",flags);
 public static void Reset(){pending=0;owner=null;}
 public static int Payable(int amount,int available,int money){return Math.Min(Math.Max(0,amount),Math.Max(0,available-money));}
 public static void Credit(GameProgressManager g,int total){
 int amount=total-g.Money;if(amount<=0||amount>1000000)return;
 if(owner!=g||runAtCredit!=g.CompletedVaults)pending=0;
 owner=g;runAtCredit=g.CompletedVaults;pending=Math.Min(1000000,pending+amount);Retry();}
 public static void Retry(){
 if(pending==0)return;
 if(!owner||owner!=GameProgressManager.Instance||owner.CompletedVaults!=runAtCredit){Reset();return;}
 int n=Payable(pending,owner.TotalDepositedCoins,owner.Money);if(n<=0)return;
 setter.Invoke(owner,new object[]{owner.Money+n});pending-=n;
 if(changed!=null){var ev=changed.GetValue(owner) as Action;if(ev!=null)ev();}
 }
}



