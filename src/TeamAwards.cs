using System;
using System.Collections.Generic;
using Steamworks;
using GoldDigger;

// Only the 15 ordinary achievements. The timed leaderboard award stays local.
public static class TeamAwards {
    const int Shared = 0x7fff;
    const byte Packet = 19;
    static GameProgressManager owner;
    static CSteamID room;
    static string level;
    static int run, seen;
    static readonly Dictionary<CSteamID,int> pending = new Dictionary<CSteamID,int>();
    static readonly List<CSteamID> stale = new List<CSteamID>();

    static bool Eligible(GameProgressManager g) {
        return g && g.Level != null && !g.Level.prototype && g.AchievementsEligible && !g.TestingLoadoutActive;
    }
    static bool Current(GameProgressManager g, CSteamID lobby) {
        return owner == g && room == lobby && run == g.CompletedVaults && level == g.Level.id;
    }
    public static void Reset() {
        owner = null;
        pending.Clear();
        seen = 0;
    }
    public static void Tick(CSteamID lobby,CSteamID self,List<CSteamID> members,bool ready) {
        if (!ready || lobby == CSteamID.Nil || members.Count < 2) { Reset(); return; }
        var g = GameProgressManager.Instance;
        if (!Eligible(g)) { Reset(); return; }
        int earned = g.EarnedAchievementMask & Shared;
        if (!Current(g,lobby)) {
            Reset();
            owner = g;
            room = lobby;
            level = g.Level.id;
            run = g.CompletedVaults;
            seen = earned;
            return;
        }
        int fresh = earned & ~seen;
        seen |= fresh;
        if (fresh == 0 && pending.Count == 0) return;
        stale.Clear();
        foreach (var id in pending.Keys) if (!members.Contains(id)) stale.Add(id);
        foreach (var id in stale) pending.Remove(id);
        foreach (var id in members) {
            if (id == self) continue;
            int bits;
            pending.TryGetValue(id,out bits);
            bits |= fresh;
            if (bits == 0) continue;
            var bytes = TeamProgress.Wrap(new byte[]{Packet,(byte)bits,(byte)(bits >> 8)});
            if (SteamNetworking.SendP2PPacket(id,bytes,(uint)bytes.Length,EP2PSend.k_EP2PSendReliable))
                pending.Remove(id);
            else pending[id] = bits;
        }
    }
    public static void Receive(CSteamID lobby, CSteamID self, CSteamID sender, bool ready, byte[] data, int length) {
        var g = GameProgressManager.Instance;
        if (!ready || sender == self || !Eligible(g) || !Current(g,lobby) || length != 3) return;
        int bits = (data[1] | (data[2] << 8)) & Shared & ~g.EarnedAchievementMask;
        if (bits == 0) return;
        g.RecordAchievements(bits);
        int accepted = bits & g.EarnedAchievementMask;
        seen |= accepted;
        if (accepted == 0) return;
        var steam = SteamService.Instance;
        if (steam != null) steam.QueueAchievements(accepted);
    }
}
