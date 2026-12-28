using System;
using System.Collections.Generic;
using GoldDigger;
using Steamworks;

class AwardTests {
    static void Check(bool ok,string name){if(!ok)throw new Exception(name);}
    static void Deliver(Session p,byte[] source){
        var b=(byte[])source.Clone();
        int len=b.Length;
        Check(TeamProgress.Receive(p,b,ref len,CSteamID.Guest),"packet must be consumed");
    }
    public static void Run(){
        var g=GameProgressManager.Instance;
        var steam=SteamService.Instance;
        var members=new List<CSteamID>{CSteamID.Guest,CSteamID.Host,CSteamID.Other,(CSteamID)4};
        var room=CSteamID.Host;
        var guest=CSteamID.Guest;
        g.EarnedAchievementMask=1;
        TeamAwards.Tick(room,guest,members,true);
        Check(SteamNetworking.calls==0,"do not import past awards");
        g.EarnedAchievementMask|=0x8000;
        TeamAwards.Tick(room,guest,members,true);
        Check(SteamNetworking.calls==0,"exclude speedrun");
        g.EarnedAchievementMask|=0x4004;
        SteamNetworking.fail=CSteamID.Other;
        TeamAwards.Tick(room,guest,members,true);
        Check(SteamNetworking.calls==3,"guest to all three peers");
        SteamNetworking.fail=CSteamID.Nil;
        TeamAwards.Tick(room,guest,members,true);
        Check(SteamNetworking.calls==4,"retry just the failed peer");
        var packet=SteamNetworking.msg;
        foreach(var user in members){
            if(user==guest)continue;
            TeamAwards.Reset();g.EarnedAchievementMask=0;steam.queued=steam.calls=0;
            var p=new Session{_self=user};
            TeamAwards.Tick(room,user,members,true);
            p._levelMismatch=true;Deliver(p,packet);p._levelMismatch=false;
            g.Level.id="other";Deliver(p,packet);g.Level.id="Mine";
            g.CompletedVaults++;Deliver(p,packet);g.CompletedVaults--;
            g.AchievementsEligible=false;Deliver(p,packet);g.AchievementsEligible=true;
            g.TestingLoadoutActive=true;Deliver(p,packet);g.TestingLoadoutActive=false;
            g.Level.prototype=true;Deliver(p,packet);g.Level.prototype=false;
            Deliver(p,TeamProgress.Wrap(new byte[]{19,0,128}));
            Deliver(p,TeamProgress.Wrap(new byte[]{19,1}));
            Check(steam.calls==0&&g.EarnedAchievementMask==0,"ignore ineligible or invalid data");
            Deliver(p,packet);Deliver(p,packet);
            Check(steam.calls==1&&steam.queued==0x4004&&g.EarnedAchievementMask==0x4004,"exactly once");
            TeamAwards.Tick(room,user,members,true);
            Check(SteamNetworking.calls==4,"no echo");
        }
        TeamAwards.Tick(CSteamID.Nil,guest,members,false);
        g.EarnedAchievementMask|=2;
        TeamAwards.Tick(room,guest,members,true);
        Check(SteamNetworking.calls==4,"no replay on reconnect");
        Console.WriteLine("OK 4 players, 2 simultaneous awards, retry, duplicate, no echo, eligibility, level, run, reconnect");
    }
}
