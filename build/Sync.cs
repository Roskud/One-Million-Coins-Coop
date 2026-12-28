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
 attr.ConstructorArguments[2]=new CustomAttributeArgument(mod.TypeSystem.String,"0.4.5");
 field("Version").Constant="0.4.5";
 foreach(var m in mod.GetTypes().SelectMany(y=>y.Methods).Where(x=>x.HasBody)){
 foreach(var i in m.Body.Instructions){
 if(i.OpCode==OpCodes.Ldstr)i.Operand=((string)i.Operand).Replace("0.4.4","0.4.5").Replace("Vollabgleich an alle gesendet","Запрошена синхронизация всей команды").Replace("Neu-Synchronisation angefordert","Запрошена синхронизация с хостом").Replace("Co-op: dieser Spielstand zählt nicht mehr für Speedrun-Rankings","Кооператив отключает рейтинг для этого сохранения").Replace("Co-op: anderes Level als Host!","У вас с хостом разные уровни!").Replace("Münzen mit Host synchronisiert (","Монеты синхронизированы (").Replace(" übrig)"," осталось)").Replace(" – synchron"," • синхронизировано");
 }}
 var tool=method("UpdateRemoteTool");tool.Body=new MethodBody(tool);var il=tool.Body.GetILProcessor();
 var rp=t.NestedTypes.Single(x=>x.Name=="RemotePlayer");
 Func<string,FieldDefinition> remote=n=>rp.Fields.Single(f=>f.Name==n);
 Action<string> read=delegate(string n){il.Emit(OpCodes.Ldarg_1);il.Emit(OpCodes.Ldfld,remote(n));};
 il.Emit(OpCodes.Ldarg_1);read("Tool");il.Emit(OpCodes.Stfld,remote("ShownTool"));
 il.Emit(OpCodes.Ldarg_1);read("Blob");read("Tool");
 il.Emit(OpCodes.Ldarg_0);read("Tool");il.Emit(OpCodes.Call,method("FindToolSource"));read("ToolVisual");
 il.Emit(OpCodes.Call,hook("VaultMiner","Equip"));il.Emit(OpCodes.Stfld,remote("ToolVisual"));il.Emit(OpCodes.Ret);
 var handle=method("HandlePacket");var start=handle.Body.Instructions.First();
 Before(handle,start,Op(OpCodes.Ldarg_2),Op(OpCodes.Ldarg_3),Op(OpCodes.Ldarg_1),Op(OpCodes.Ldarg_0),Instruction.Create(OpCodes.Ldfld,field("_host")),Op(OpCodes.Ldarg_0),Instruction.Create(OpCodes.Call,method("get_IsHost")),Op(OpCodes.Ldarg_0),Instruction.Create(OpCodes.Call,method("get_HasField")),Op(OpCodes.Ldarg_0),Instruction.Create(OpCodes.Ldfld,field("_levelMismatch")),Instruction.Create(OpCodes.Call,hook("LobbyRules","Accept")),Instruction.Create(OpCodes.Brtrue,start),Op(OpCodes.Ret));
 var skills=method("ApplySkills");var skill=skills.Body.Variables[8];
 var print=skills.Body.Instructions.Single(i=>i.Previous!=null&&i.Previous.OpCode==OpCodes.Constrained&&i.Previous.Operand.ToString()=="GoldDigger.SkillId");
 print.Previous.Previous.OpCode=OpCodes.Ldloc;print.Previous.Previous.Operand=skill;
 print.Previous.OpCode=OpCodes.Nop;print.Previous.Operand=null;
 print.OpCode=OpCodes.Ldfld;print.Operand=new FieldReference("Name",mod.TypeSystem.String,skill.VariableType);
 Func<MethodDefinition,Instruction> clear=m=>m.Body.Instructions.Single(i=>i.Operand==field("_pendingRemovals")&&i.Next.Operand!=null&&i.Next.Operand.ToString().Contains("::Clear("));
 var full=method("ApplyFullState");var cl=clear(full);
 var changed=method("OnFieldChanged");
 Before(changed,changed.Body.Instructions.First(),Op(OpCodes.Ldarg_0),Instruction.Create(OpCodes.Ldfld,field("_pendingRemovals")),Instruction.Create(OpCodes.Callvirt,(MethodReference)cl.Next.Operand));
 foreach(var m in new[]{full,method("Resync")}){
 var q=clear(m);foreach(var i in new[]{q.Previous,q,q.Next}){i.OpCode=OpCodes.Nop;i.Operand=null;}}
 var flush=method("FlushClientRemovals");var sent=new VariableDefinition(mod.TypeSystem.Int32);flush.Body.Variables.Add(sent);
 Before(flush,flush.Body.Instructions.First(),Op(OpCodes.Ldarg_0),Instruction.Create(OpCodes.Ldfld,field("_packetsOut")),Instruction.Create(OpCodes.Stloc,sent));
 var first=clear(flush).Previous;
 first.OpCode=OpCodes.Ldarg_0;
 Before(flush,first.Next,Instruction.Create(OpCodes.Ldfld,field("_packetsOut")),Instruction.Create(OpCodes.Ldloc,sent),Instruction.Create(OpCodes.Beq,flush.Body.Instructions.Last()),Op(OpCodes.Ldarg_0));
 var sync=method("Resync");Before(sync,sync.Body.Instructions.First(),Op(OpCodes.Ldarg_0),Instruction.Create(OpCodes.Call,flush));
 a.Write(args[2]);
 }}

