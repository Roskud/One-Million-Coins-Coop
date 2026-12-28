using System;
using GoldDigger;
using Steamworks;
namespace UnityEngine{ public class Time{ public static float unscaledTime=9;}}
namespace Steamworks{
 public enum EP2PSend{k_EP2PSendReliable}
 public enum CSteamID{Nil,Host,Guest,Other}
 public class SteamNetworking{public static byte[] msg; public static int calls; public static CSteamID fail;public static bool SendP2PPacket(CSteamID to,byte[] buf,uint size,EP2PSend mode){calls++;msg=buf;return to!=fail;}}
 public class SteamFriends{public static string GetFriendPersonaName(CSteamID id){return id.ToString();}}
}
namespace GoldDigger{
 public enum SkillId{One,Two}
 public class Scene{public bool prototype=false;public string id="Vault";}
 public class Tree{public string Name="Test";public Tree Get(SkillId id){return this;}}
 public class SteamService{
 public static SteamService Instance=new SteamService();public int queued,calls;
 public void QueueAchievements(int mask){queued|=mask;calls++;}
}
public class GameProgressManager{
 public int EarnedAchievementMask;
 public bool AchievementsEligible=true,TestingLoadoutActive=false;
 public void RecordAchievements(int mask){if(AchievementsEligible)EarnedAchievementMask|=mask;}
 public static implicit operator bool(GameProgressManager g){return g!=null;}
 public static GameProgressManager Instance=new GameProgressManager();
 public int CompletedVaults,TotalDepositedCoins,points=1;public Scene Level=new Scene();public Tree SkillTree=new Tree();
 public int Money{get;private set;}private Action ProgressChanged=delegate{};
 public void Changed(){ProgressChanged();}
 public string SkillLockReason(SkillId id){return points>0?null:"no points";}
 public bool HasSkill(SkillId id){return points==0&&id==SkillId.One;}
 public bool TryLearnSkill(SkillId id){if(points==0)return false;points--;return true;}
 }}
class Config{public bool Value{get;set;}}
class Session{
 public CSteamID _host=CSteamID.Host,_self=CSteamID.Guest,_lobby=CSteamID.Host;
 public bool _clientSynced=true,_levelMismatch=false;public Config _cfgShareSkills=new Config{Value=true};
 public string _status="";public bool HasField{get{return true;}}
 public void Toast(string s){}
 static void Check(bool ok,string s){if(!ok)throw new Exception(s);}
 static void Main(){
 ulong id;
 Check(LobbyCode.Parse("109775241001234567",out id),"Steam lobby");
 foreach(string wrong in new[]{"","76561198000000000","12345","hello","-1","18446744073709551616"})Check(!LobbyCode.Parse(wrong,out id),"invalid id");
 var g=GameProgressManager.Instance;var p=new Session();
 for(byte k=1;k<=16;k++){
 var buf=new byte[]{k,42,99,124};var b=TeamProgress.Wrap(buf);int n=b.Length;
 Check(!TeamProgress.Receive(p,b,ref n,CSteamID.Host)&&n==4&&b[0]==k&&b[1]==42&&b[3]==124,"wire "+k);}
 var move=TeamProgress.Wrap(new byte[]{2,1});int len=move.Length;g.Level.id="Mine";
 Check(TeamProgress.Receive(p,move,ref len,CSteamID.Host)&&p._levelMismatch&&!p._clientSynced,"scene");
 p=new Session();var coins=TeamProgress.Wrap(new byte[]{12,10});len=coins.Length;g.CompletedVaults++;
 Check(TeamProgress.Receive(p,coins,ref len,CSteamID.Host),"old run");
 TeamProgress.Credit(g,105);Check(g.Money==0,"early");
 g.TotalDepositedCoins=44;TeamProgress.Retry();Check(g.Money==44,"partial");
 g.TotalDepositedCoins=115;TeamProgress.Retry();TeamProgress.Retry();Check(g.Money==105,"late");
 TeamProgress.Credit(g,200);g.CompletedVaults++;g.TotalDepositedCoins=201;TeamProgress.Retry();Check(g.Money==115,"cancel");
  foreach(var who in new[]{CSteamID.Guest,CSteamID.Other,CSteamID.Host}){
 byte[] msg=TeamProgress.Wrap(new byte[]{5,1,0,0,0,253,3,0,0});int n=msg.Length;
 Check(!TeamProgress.Receive(p,msg,ref n,who)&&n==9&&BitConverter.ToInt32(msg,5)==1021,"skill");
 }
 var old=new byte[12];old[0]=17;len=old.Length;Check(TeamProgress.Receive(p,old,ref len,CSteamID.Guest),"legacy");
 AwardTests.Run();
 Console.WriteLine("OK direct skill packet, old requests ignored, level/credit tests");}}
