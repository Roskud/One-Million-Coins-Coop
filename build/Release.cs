using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class Fix{
 static Instruction Op(OpCode op){return Instruction.Create(op);}
 static void Before(MethodDefinition m,Instruction p,params Instruction[] items){foreach(var i in items)m.Body.GetILProcessor().InsertBefore(p,i);}
 static void Main(string[] args){
 
 var a=AssemblyDefinition.ReadAssembly(args[0]);var mod=a.MainModule;
 var h=AssemblyDefinition.ReadAssembly(args[1]);
 Func<string,string,MethodReference> hook=(s,n)=>mod.ImportReference(h.MainModule.GetType(s).Methods.Single(m=>m.Name==n));
 var t=mod.GetType("OMCCoop.CoopPlugin");
 Func<string,MethodDefinition> method=n=>t.Methods.Single(x=>x.Name==n);
 Func<string,FieldDefinition> field=n=>t.Fields.Single(x=>x.Name==n);
 var attr=t.CustomAttributes.Single(x=>x.AttributeType.Name=="BepInPlugin");
 attr.ConstructorArguments[2]=new CustomAttributeArgument(mod.TypeSystem.String,"0.5.0");
 field("Version").Constant="0.5.0";
 foreach(var m in mod.GetTypes().SelectMany(y=>y.Methods).Where(x=>x.HasBody)){
 foreach(var i in m.Body.Instructions){
 if((m.Name=="OnGUI"||m.Name=="DrawMenu") && i.OpCode==OpCodes.Ldc_I4 && ((int)i.Operand==420||(int)i.Operand==380) && i.Next.OpCode==OpCodes.Sub && i.Previous.Operand.ToString().Contains("get_width")){
 i.Previous.OpCode=OpCodes.Nop;i.Previous.Operand=null;i.Operand=16;i.Next.OpCode=OpCodes.Nop;}
 
 if(i.OpCode==OpCodes.Ldstr)i.Operand=((string)i.Operand).Replace("0.4.5","0.5.0").Replace("0.4.9","0.5.0").Replace("Co-op: HOST – ","Хост  •  Напарников в лобби: ").Replace(" Mitspieler","").Replace("Co-op: HOST (übernommen)","Теперь вы хост").Replace("Co-op: neuer Host ","Новый хост — ").Replace("Co-op: bereit","Кооператив готов").Replace("Co-op: offline","Кооператив отключён").Replace("omc_coop_four","omc_coop_four_v50").Replace("Vollabgleich an alle gesendet","Запрошена синхронизация всей команды").Replace("Neu-Synchronisation angefordert","Запрошена синхронизация с хостом").Replace("Co-op: dieser Spielstand zählt nicht mehr für Speedrun-Rankings","Кооператив отключает рейтинг для этого сохранения").Replace("Co-op: anderes Level als Host!","У вас с хостом разные уровни!").Replace("Münzen mit Host synchronisiert (","Монеты синхронизированы (").Replace(" übrig)"," осталось)").Replace(" – synchron"," • синхронизировано").Replace("Pocket-Bank von ","Карманный банк — ").Replace(" – Interact halten zum Abliefern"," • удерживайте E для сдачи").Replace("Falle von ","Ловушка — ").Replace("Lobby von ","Лобби — ").Replace("Lobby konnte nicht erstellt werden: ","Не удалось создать лобби: ").Replace("Lobby-Beitritt fehlgeschlagen: ","Не удалось войти в лобби: ").Replace("Die letzte Münze wurde freigelegt!","Открыта последняя монета!").Replace(" trägt die letzte Münze"," несёт последнюю монету").Replace("Eine Million Münzen – gemeinsam geschafft!","Миллион монет — собрано вместе!").Replace(" Skill(s) von "," навыков от ").Replace(" übernommen."," получено.");
 }}
 field("LobbyKey").Constant="omc_coop_four_v50";
 var drawToasts=method("DrawToasts");drawToasts.Body=new MethodBody(drawToasts);var dtIl=drawToasts.Body.GetILProcessor();dtIl.Emit(OpCodes.Ldarg_0);dtIl.Emit(OpCodes.Call,hook("VaultPanel","DrawToasts"));dtIl.Emit(OpCodes.Ret);
 var busy=method("IsDepositBusyRemotely");busy.Body=new MethodBody(busy);var busyIl=busy.Body.GetILProcessor();busyIl.Emit(OpCodes.Ldc_I4_0);busyIl.Emit(OpCodes.Ret);
 var marker=method("ApplyMarker");
 var stationStr=marker.Body.Instructions.Single(i=>i.OpCode==OpCodes.Ldstr&&(string)i.Operand=="Station_");
 for(var cur=stationStr.Next;cur!=null;cur=cur.Next){
 if(cur.OpCode==OpCodes.Call&&cur.Operand!=null&&cur.Operand.ToString().Contains("::CreateMarker(")){
 cur.Operand=hook("VaultMiner","SpawnStation");break;}}
 var applyMoney=method("ApplyMoney");
 var creditCall=applyMoney.Body.Instructions.Single(i=>i.Operand==method("SetMoney"));
 creditCall.Operand=hook("TeamProgress","Credit");
 var afterCredit=creditCall.Next;
 Before(applyMoney,afterCredit,Op(OpCodes.Ldarg_0),Op(OpCodes.Ldarg_1),Op(OpCodes.Ldarg_2),Instruction.Create(OpCodes.Call,hook("VaultMiner","NotifyRemoteDeposit")));
 var receive=method("HandlePacket");var start=receive.Body.Instructions.First();
 Before(receive,start,Op(OpCodes.Ldarg_0),Op(OpCodes.Ldarg_2),Instruction.Create(OpCodes.Ldarga,receive.Parameters[2]),Op(OpCodes.Ldarg_1),Instruction.Create(OpCodes.Call,hook("TeamProgress","Receive")),Instruction.Create(OpCodes.Brfalse,start),Op(OpCodes.Ret));
 var send=method("Send");Before(send,send.Body.Instructions.First(),Op(OpCodes.Ldarg_2),Instruction.Create(OpCodes.Call,hook("TeamProgress","Wrap")),Instruction.Create(OpCodes.Starg,send.Parameters[1]));
 // Money credit + remote deposit animation already patched above
 var sync=method("SyncCollectedCoins");var end=sync.Body.Instructions.Last();end.OpCode=OpCodes.Call;end.Operand=hook("TeamProgress","Retry");sync.Body.GetILProcessor().Emit(OpCodes.Ret);
 foreach(var m in new[]{method("LeaveLobby"),method("OnFieldChanged"),method("OnLobbyEnter"),method("SetMoney")}){
 Before(m,m.Body.Instructions.First(),Instruction.Create(OpCodes.Call,hook("TeamProgress","Reset")));}
 var update=method("Update");
 var next=update.Body.Instructions.Single(i=>i.Operand==method("UpdateInternal")).Next;
 Before(update,next,
    Op(OpCodes.Ldarg_0), Instruction.Create(OpCodes.Ldfld,field("_lobby")),
    Op(OpCodes.Ldarg_0), Instruction.Create(OpCodes.Ldfld,field("_self")),
    Op(OpCodes.Ldarg_0), Instruction.Create(OpCodes.Ldfld,field("_members")),
    Op(OpCodes.Ldarg_0), Instruction.Create(OpCodes.Call,method("get_IsHost")),
    Op(OpCodes.Ldarg_0), Instruction.Create(OpCodes.Ldfld,field("_clientSynced")), Op(OpCodes.Or),
    Op(OpCodes.Ldarg_0), Instruction.Create(OpCodes.Ldfld,field("_levelMismatch")), Op(OpCodes.Ldc_I4_0), Op(OpCodes.Ceq), Op(OpCodes.And),
    Op(OpCodes.Ldarg_0), Instruction.Create(OpCodes.Call,method("get_HasField")), Op(OpCodes.And),
    Instruction.Create(OpCodes.Call,hook("TeamAwards","Tick")));
 foreach(var n in new[]{"LeaveLobby","OnLobbyEnter","OnFieldChanged"}){
    var m=method(n); Before(m,m.Body.Instructions.First(),Instruction.Create(OpCodes.Call,hook("TeamAwards","Reset")));}
 a.Write(args[2]);
 }}
