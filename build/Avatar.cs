using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
class Upgrade {
 static void Main(string[] args){
 
 var a=AssemblyDefinition.ReadAssembly(args[0]);var mod=a.MainModule;
 var h=AssemblyDefinition.ReadAssembly(args[1]);
 Func<string,string,MethodReference> hook=(s,n)=>mod.ImportReference(h.MainModule.GetType(s).Methods.Single(m=>m.Name==n));
 var t=mod.GetType("OMCCoop.CoopPlugin");
 Func<string,MethodDefinition> method=n=>t.Methods.Single(x=>x.Name==n);
 var attr=t.CustomAttributes.Single(x=>x.AttributeType.Name=="BepInPlugin");
 attr.ConstructorArguments[2]=new CustomAttributeArgument(mod.TypeSystem.String,"0.4.4");
 t.Fields.Single(f=>f.Name=="Version").Constant="0.4.4";
 foreach(var m in mod.GetTypes().SelectMany(y=>y.Methods).Where(x=>x.HasBody)){
 foreach(var i in m.Body.Instructions){
 if(i.OpCode==OpCodes.Ldstr)i.Operand=((string)i.Operand).Replace("0.4.3","0.4.4").Replace(" ist beigetreten"," в игре").Replace(" hat die Lobby verlassen"," вышел из лобби").Replace("Einladung an ","Приглашение для ").Replace(" gesendet"," отправлено").Replace("Rankings für diesen Spielstand deaktiviert (Co-op)","В кооперативе рейтинг отключён").Replace("Co-op: Lobby wird erstellt…","Создание лобби…").Replace("Co-op: Beitritt…","Подключение…");
 if(m.Name=="TickRemotePlayers"&&i.OpCode==OpCodes.Ldc_R4&&new[]{0.18f,.25f,.08f}.Contains((float)i.Operand))i.Operand=0f;
 if(i.Operand==method("DrawMenu")){i.OpCode=OpCodes.Call;i.Operand=hook("VaultPanel","Draw");}
 if((m.Name=="OnLobbyEnter"||m.Name=="TickRemotePlayers")&&i.OpCode.OperandType==OperandType.ShortInlineBrTarget){
 i.OpCode=(OpCode)typeof(OpCodes).GetFields().Select(f=>f.GetValue(null)).OfType<OpCode>().Single(op=>op.Name+".s"==i.OpCode.Name);}
 }}
 var create=method("CreateBlob");create.Body=new MethodBody(create);var il=create.Body.GetILProcessor();
 il.Emit(OpCodes.Ldarg_1);il.Emit(OpCodes.Ldarg_2);il.Emit(OpCodes.Call,hook("VaultMiner","Spawn"));il.Emit(OpCodes.Ret);
 var tick=method("TickRemotePlayers");il=tick.Body.GetILProcessor();
 var point=tick.Body.Instructions.Single(i=>i.OpCode==OpCodes.Ldstr&&(string)i.Operand=="Body");
 var rp=t.NestedTypes.Single(x=>x.Name=="RemotePlayer");
 il.InsertBefore(point,Instruction.Create(OpCodes.Dup));
 foreach(var n in new[]{"Pitch","Dig"}){
 il.InsertBefore(point,Instruction.Create(OpCodes.Ldloc_2));
 il.InsertBefore(point,Instruction.Create(OpCodes.Ldfld,rp.Fields.Single(f=>f.Name==n)));}
 il.InsertBefore(point,Instruction.Create(OpCodes.Call,hook("VaultMiner","Look")));
 var enter=method("OnLobbyEnter");il=enter.Body.GetILProcessor();
 point=enter.Body.Instructions.Single(i=>i.OpCode==OpCodes.Ldstr&&((string)i.Operand).Contains("лобби открыто")).Next.Next;
 il.InsertBefore(point,Instruction.Create(OpCodes.Ldarg_0));
 il.InsertBefore(point,Instruction.Create(OpCodes.Ldfld,t.Fields.Single(f=>f.Name=="_lobby")));
 il.InsertBefore(point,Instruction.Create(OpCodes.Call,hook("VaultPanel","Enter")));
 a.Write(args[2]);
 }}


