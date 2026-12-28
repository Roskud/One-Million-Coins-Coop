using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
using System.IO;
class Patch {
 static void Main(string[] args){
 var a=AssemblyDefinition.ReadAssembly(args[0]);
 var t=a.MainModule.GetType("OMCCoop.CoopPlugin");
 var attr=t.CustomAttributes.Single(x=>x.AttributeType.Name=="BepInPlugin");
 attr.ConstructorArguments[2]=new CustomAttributeArgument(a.MainModule.TypeSystem.String,"0.4.3");
 t.Fields.Single(f=>f.Name=="Version").Constant="0.4.3";
 t.Fields.Single(f=>f.Name=="LobbyKey").Constant="omc_coop_four";
 var map=File.ReadAllLines("ru.txt").Select(l=>l.Split('|')).ToDictionary(x=>x[0],x=>x[1]);
 var bc=t.Methods.Single(m=>m.Name=="Broadcast");
 var route=new MethodDefinition("SendShared",MethodAttributes.Private,bc.ReturnType);
 foreach(var p in bc.Parameters)route.Parameters.Add(new ParameterDefinition(p.ParameterType));
 int changes=0,limit=0;
 foreach(var m in a.MainModule.GetTypes().SelectMany(y=>y.Methods).Where(x=>x.HasBody)){
 foreach(var i in m.Body.Instructions){
 if(i.OpCode==OpCodes.Ldstr){
 var s=(string)i.Operand;
 i.Operand=map.ContainsKey(s)?map[s]:s.Replace("0.4.2","0.4.3");
 }
 if(m.Name=="Awake" && i.OpCode==OpCodes.Ldc_I4_8 && i.Next.Operand.ToString().Contains("AcceptableValueRange")){i.OpCode=OpCodes.Ldc_I4_4;limit++;}
 if(i.Operand==bc && new[]{"OnLocalMoneyAdded","OnLocalSpill","OnLocalSpillRecover"}.Contains(m.Name)){i.Operand=route;changes++;}
 }}
 if(changes!=3||limit!=1)throw new Exception();
 t.Methods.Add(route);
 var il=route.Body.GetILProcessor();
 var client=Instruction.Create(OpCodes.Ldarg_0);
 il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Call,t.Methods.Single(x=>x.Name=="get_IsHost"));il.Emit(OpCodes.Brfalse_S,client);
 il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Ldarg_1);il.Emit(OpCodes.Ldarg_2);il.Emit(OpCodes.Call,bc);il.Emit(OpCodes.Ret);
 il.Append(client);il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Ldfld,t.Fields.Single(x=>x.Name=="_host"));
 il.Emit(OpCodes.Ldarg_1);il.Emit(OpCodes.Ldarg_2);il.Emit(OpCodes.Call,t.Methods.Single(x=>x.Name=="Send"));il.Emit(OpCodes.Ret);
 a.Write(args[1]);
 }}
