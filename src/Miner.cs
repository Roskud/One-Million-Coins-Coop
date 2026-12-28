using UnityEngine;
using System.Collections.Generic;
public class VaultMiner:MonoBehaviour{
 static Dictionary<int,Mesh> meshes=new Dictionary<int,Mesh>();
 static Dictionary<int,Material> paints=new Dictionary<int,Material>();
 Transform torso,head,arm,other,leg,second,knee,knee2,elbow,leftElbow;
 Vector3 last; float stride,motion,aim,hit,eye=1.6f;
 const int navy=0x203042, fabric=0x394F60, rubber=0x161D25, brass=0xF59D22, steel=0x82919A, white=0xFFEAC1, glass=0x103044, leather=0x794329;
 static Material Paint(int rgb){
 Material m;if(paints.TryGetValue(rgb,out m))return m;
 m=new Material(Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Universal Render Pipeline/Simple Lit")??Shader.Find("Standard")??Shader.Find("Sprites/Default"));
 Color c=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
 foreach(string k in new[]{"_BaseColor","_Color"})if(m.HasProperty(k))m.SetColor(k,c);
 if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",rgb==glass?.86f:rgb==brass?.4f:.16f);
 if(rgb==white&&m.HasProperty("_EmissionColor")){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*1.6f);}
 return paints[rgb]=m;}
 static Mesh Shape(int style){
 Mesh m;if(meshes.TryGetValue(style,out m))return m;
 float[] radii=style==1?new float[]{0,.86f,1,.98f,.90f,.72f,.45f,0}:new float[]{0,.82f,.97f,1,1,.97f,.82f,0};
 float[] levels=style==1?new float[]{-.5f,-.5f,-.44f,-.18f,.09f,.31f,.45f,.5f}:new float[]{-.5f,-.5f,-.46f,-.37f,.37f,.46f,.5f,.5f};
 int n=24;var verts=new List<Vector3>();var tri=new List<int>();
 for(int j=0;j<8;j++)for(int i=0;i<n;i++){
 float a=i*2*Mathf.PI/n,x=Mathf.Cos(a),z=Mathf.Sin(a),e=style==0?.46f:1f;
 verts.Add(new Vector3(Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),e)*radii[j]*.5f,levels[j],Mathf.Sign(z)*Mathf.Pow(Mathf.Abs(z),e)*radii[j]*.5f));
 if(j>0){int k=(j-1)*n+i,b=(j-1)*n+(i+1)%n;tri.AddRange(new[]{k,k+n,b,b,k+n,b+n});}}
 m=new Mesh();m.name="Vault workwear";m.vertices=verts.ToArray();m.triangles=tri.ToArray();m.RecalculateNormals();m.RecalculateBounds();return meshes[style]=m;}
 static Transform Joint(Transform p,string name,float x,float y,float z){
 Transform t=new GameObject(name).transform;t.SetParent(p,false);t.localPosition=new Vector3(x,y,z);return t;}
 static Transform Part(Transform p,int color,float x,float y,float z,float w,float h,float d,int style=0){
 Transform t=Joint(p,"Gear",x,y,z);t.localScale=new Vector3(w,h,d);
 t.gameObject.AddComponent<MeshFilter>().sharedMesh=Shape(style);t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint(color);return t;}
 public static GameObject Spawn(string name,Color tint){
 GameObject g=new GameObject("VaultMiner_"+name);var v=g.AddComponent<VaultMiner>();v.Build(tint);return g;}
 void Build(Color tint){
 Color32 c=Color.Lerp(tint,Color.gray,.19f);int team=(c.r<<16)+(c.g<<8)+c.b;
 var cam=Camera.main;if(cam){var ctrl=cam.GetComponentInParent<CharacterController>();if(ctrl&&ctrl.enabled)eye=Mathf.Clamp(cam.transform.position.y-ctrl.bounds.min.y,1.25f,2f);}
 var rig=Joint(transform,"Rig",0,-eye,0);rig.localScale=Vector3.one*(eye/1.6f);
 torso=Joint(rig,"Jacket",0,.85f,0);
 Part(torso,navy,0,.24f,0,.49f,.62f,.35f);
 Part(torso,fabric,0,.42f,0,.54f,.29f,.37f);
 Part(torso,rubber,0,.035f,0,.54f,.106f,.39f);
 Part(torso,steel,0,.035f,.206f,.124f,.076f,.025f);
 Part(torso,brass,0,.035f,.222f,.08f,.041f,.012f);
 Part(torso,rubber,0,.55f,0,.39f,.135f,.32f,2);
 Part(torso,leather,0,.3f,-.248f,.445f,.51f,.21f);
 Part(torso,navy,0,.23f,-.356f,.37f,.255f,.065f);
 Part(torso,brass,0,.45f,-.35f,.435f,.12f,.06f);
 Part(torso,team,0,.228f,-.392f,.22f,.04f,.012f);
 head=Joint(torso,"Helmet",0,.62f,0);
 Part(head,rubber,0,.106f,0,.435f,.388f,.397f);
 Part(head,steel,0,.13f,.106f,.45f,.202f,.263f);
 Part(head,glass,0,.13f,.128f,.427f,.174f,.255f);
 Part(head,0x498194,-.079f,.181f,.255f,.16f,.011f,.006f);
 Part(head,brass,0,.325f,0,.51f,.265f,.488f,1);
 Part(head,brass,0,.241f,.036f,.555f,.05f,.582f,2);
 Part(head,rubber,0,.296f,0,.513f,.057f,.482f,2);
 Part(head,brass,0,.42f,0,.066f,.09f,.32f);
 Part(head,rubber,0,.309f,.238f,.141f,.144f,.087f);
 Part(head,white,0,.309f,.287f,.099f,.02f,.096f,2).localRotation=Quaternion.Euler(90,0,0);
 for(int i=-1;i<=1;i+=2){
 Part(head,team,i*.22f,.103f,0,.069f,.178f,.154f);
 Part(torso,leather,i*.157f,.347f,.184f,.08f,.47f,.041f).localRotation=Quaternion.Euler(0,0,-i*6);
 Part(torso,brass,i*.154f,.328f,.209f,.088f,.063f,.022f);
 Part(torso,leather,i*.185f,.05f,.182f,.13f,.145f,.09f);
 var a=Joint(torso,"Sleeve",i*.32f,.457f,0);
 Part(a,fabric,0,-.116f,0,.192f,.332f,.222f);
 Part(a,team,0,-.112f,0,.197f,.078f,.229f);
 var f=Joint(a,"Elbow",0,-.265f,0);
 Part(f,navy,0,-.092f,0,.17f,.25f,.19f);
 Part(f,brass,0,-.19f,0,.18f,.044f,.19f);
 Part(f,rubber,0,-.264f,0,.165f,.17f,.167f);
 Part(f,leather,-i*.065f,-.24f,.064f,.079f,.102f,.087f);
 var l=Joint(rig,"Boot",i*.144f,.831f,0);
 Part(l,navy,0,-.223f,0,.237f,.494f,.285f);
 var sh=Joint(l,"Knee",0,-.405f,0);if(i==1)knee=sh;else knee2=sh;Part(sh,fabric,0,-.072f,0,.214f,.35f,.239f);
 Part(sh,rubber,0,-.018f,.105f,.18f,.189f,.086f);
 Part(sh,leather,0,-.256f,0,.23f,.222f,.264f);
 Part(sh,brass,0,-.179f,0,.236f,.039f,.27f);
 Part(sh,rubber,0,-.335f,.052f,.24f,.179f,.387f);
 Part(sh,0x35404B,0,-.398f,.052f,.245f,.056f,.395f);
 if(i==1){arm=a;elbow=f;leg=l;}else{other=a;leftElbow=f;second=l;}
 }}
 public static void Look(Transform root,float pitch,float dig){
 var v=root.GetComponent<VaultMiner>();if(v){v.aim=Mathf.Clamp(Mathf.DeltaAngle(0,pitch),-65,65);v.hit=Mathf.Sin(dig*Mathf.PI);}}
  Transform held;
 static void MeshCopy(Transform src,Transform dst,ref Bounds bounds,ref bool found){
 var mf=src.GetComponent<MeshFilter>();var mr=src.GetComponent<MeshRenderer>();
 if(mf&&mr&&mf.sharedMesh&&mr.sharedMaterial&&mf.sharedMesh.vertexCount>0){
 dst.gameObject.AddComponent<MeshFilter>().sharedMesh=mf.sharedMesh;var renderer=dst.gameObject.AddComponent<MeshRenderer>();renderer.sharedMaterials=mr.sharedMaterials;
 var b=mf.sharedMesh.bounds;for(int n=0;n<8;n++){
 var pt=dst.TransformPoint(b.center+Vector3.Scale(b.extents,new Vector3((n&1)==0?-1:1,(n&2)==0?-1:1,(n&4)==0?-1:1)));
 if(!found){bounds=new Bounds(pt,Vector3.zero);found=true;}else bounds.Encapsulate(pt);}}
 foreach(Transform sub in src){
 if(!sub.gameObject.activeSelf)continue;
 var t=Joint(dst,"Mesh",0,0,0);t.localPosition=sub.localPosition;t.localRotation=sub.localRotation;t.localScale=sub.localScale;MeshCopy(sub,t,ref bounds,ref found);}
 }
 public static GameObject Equip(GameObject root,int id,GameObject src,GameObject old){
 if(old){old.SetActive(false);Destroy(old);}
 if(!root)return null;var miner=root.GetComponent<VaultMiner>();if(!miner)return null;
 miner.held=null;if(id==0)return null;
 var grip=Joint(root.transform,"Tool_"+id,0,0,0);miner.held=grip;
 float size=id==1?1.32f:id==2?.54f:id==4?.25f:id==24?1.18f:id==29?.29f:.83f;
 var art=new GameObject("Display").transform;bool found=false;Bounds box=new Bounds();
 try{if(src){art.localRotation=src.transform.localRotation;MeshCopy(src.transform,art,ref box,ref found);}}
 catch(System.Exception e){Debug.LogWarning("VaultCrew: "+e.Message);found=false;}
 var span=Mathf.Max(box.size.x,Mathf.Max(box.size.y,box.size.z));
 if(found&&span>.0001f&&span<10000f){
 float scale=size/span;art.SetParent(grip,false);art.localScale=Vector3.one*scale;
 art.localPosition=-box.center*scale+Vector3.forward*size*(id==1||id==24?.15f:.27f);
 }else{
 art.gameObject.SetActive(false);Destroy(art.gameObject);
 if(id==1||id==24){
 Part(grip,leather,0,0,.15f,.052f,.052f,.94f);
 Part(grip,rubber,0,0,-.29f,.08f,.08f,.2f);
 Part(grip,steel,0,0,.59f,.085f,.078f,.2f);
 if(id==1){Part(grip,steel,0,0,.79f,.31f,.042f,.36f);
 for(int j=-1;j<2;j+=2)Part(grip,steel,j*.144f,.028f,.76f,.028f,.074f,.30f);}
 else{Part(grip,steel,0,0,.7f,.5f,.054f,.055f);for(int j=-3;j<=3;j++)Part(grip,steel,j*.073f,-.062f,.7f,.025f,.15f,.03f);}
 }else if(id==2||id==4){
 grip.localScale=Vector3.one*(id==4?.53f:1f);
 Part(grip,0xCE3528,0,0,0,.41f,.112f,.118f);for(int j=-1;j<2;j+=2){
 Part(grip,0xCE3528,j*.147f,0,.154f,.117f,.11f,.36f);Part(grip,steel,j*.147f,0,.36f,.118f,.112f,.1f);}}
 else{Part(grip,rubber,0,0,0,.09f,.23f,.10f);
 Part(grip,brass,0,.114f,.085f,.233f,.217f,.42f);
 Part(grip,steel,0,.103f,.424f,.149f,.153f,.4f);
 Part(grip,navy,0,.104f,.622f,.246f,.19f,.12f);}
 }
 return grip.gameObject;}

 void OnEnable(){last=transform.position;}
 void LateUpdate(){
 float dt=Time.deltaTime;if(dt<=0||!head)return;
 Vector3 diff=transform.position-last;last=transform.position;diff.y=0;
 float speed=diff.magnitude/dt;
 motion=Mathf.Lerp(motion,Mathf.Clamp01(speed*.42f),1-Mathf.Exp(-dt*12));
 stride+=Mathf.Min(speed,5)*dt*4.6f;
 float swing=Mathf.Sin(stride)*motion,k=1-Mathf.Exp(-dt*13);
 float lift=Mathf.Cos(stride)*motion;float r=Mathf.Max(0,lift)*42f,l=Mathf.Max(0,-lift)*42f;
 leg.localRotation=Quaternion.Euler(-swing*26-r*.55f,0,0);second.localRotation=Quaternion.Euler(swing*26-l*.55f,0,0);
 knee.localRotation=Quaternion.Euler(r,0,0);knee2.localRotation=Quaternion.Euler(l,0,0);
 torso.localRotation=Quaternion.Euler(aim*.15f+hit*13+motion*5,6*swing,0);
 torso.localPosition=new Vector3(0,.85f+.034f*Mathf.Abs(swing)+.006f*Mathf.Sin(Time.time*2),0);
 head.localRotation=Quaternion.Slerp(head.localRotation,Quaternion.Euler(aim*.58f,0,0),k);
 Transform tool=held;
 float reach=tool?-35+aim*.32f:-7+swing*24;
 arm.localRotation=Quaternion.Euler(reach-hit*42,0,4);
 other.localRotation=Quaternion.Euler(-6-swing*24-hit*24,0,-4);
 elbow.localRotation=Quaternion.Euler(tool?-62:-13,0,0);leftElbow.localRotation=Quaternion.Euler(-15,0,0);
 if(tool){tool.position=elbow.TransformPoint(0,-.26f,.04f);tool.localRotation=Quaternion.Slerp(tool.localRotation,Quaternion.Euler(aim*.74f+hit*21,0,0),k);}
 }}
public static class VaultPanel{
  static GameObject sample,display;
 static int sampleTool;
 static string[] titles={"Руки","Лопата","Магнит","Пылесос","Мини-магнит"};
 static void Preview(){
 if(!sample){
 var cam=Camera.main;if(!cam){Say("Сначала загрузи уровень");return;}
 var dir=Vector3.ProjectOnPlane(cam.transform.forward,Vector3.up).normalized;
 if(dir.sqrMagnitude<.5f)return;
 sample=VaultMiner.Spawn("Preview",new Color(.65f,.91f,.23f));
 sample.transform.position=cam.transform.position+dir*3.25f;
 sample.transform.rotation=Quaternion.LookRotation(-dir);
 Object.Destroy(sample,45);sampleTool=0;display=null;}
 else sampleTool=(sampleTool+1)%5;
 GameObject src=null;
 try{
 var lookup=plugin.GetType().GetMethod("FindToolSource",flags);
 if(sampleTool>0)src=lookup.Invoke(plugin,new object[]{System.Enum.ToObject(lookup.GetParameters()[0].ParameterType,sampleTool)}) as GameObject;
 }catch(System.Exception e){Debug.LogWarning(e.Message);}
 display=VaultMiner.Equip(sample,sampleTool,src,display);}

 static bool details,invite;
 static string code="",notice="";
 static float until,wait;
 static object plugin;
 const System.Reflection.BindingFlags flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic;
 static T Get<T>(string name){return (T)plugin.GetType().GetField(name,flags).GetValue(plugin);}
 static void Run(string name,params object[] args){plugin.GetType().GetMethod(name,flags).Invoke(plugin,args);}
 static void Say(string msg){notice=msg;until=Time.unscaledTime+4f;}
 static void Invite(Steamworks.CSteamID id){
 if(Steamworks.SteamUtils.IsOverlayEnabled())Steamworks.SteamFriends.ActivateGameOverlayInviteDialog(id);
 else {details=true;Say("Оверлей выключен. Выбери друга в списке.");}}
 public static void Enter(Steamworks.CSteamID id){
 details=false;until=0;if(invite&&Time.unscaledTime<wait+12)Invite(id);invite=false;}
 static Color gold=new Color(1,.74f,.25f),dark=new Color(.065f,.087f,.118f,.98f);
 static void Fill(Rect r,Color color){GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
 static void Label(float x,float y,string s,int size,Color color){
 var st=new GUIStyle(GUI.skin.label);st.fontSize=size;st.fontStyle=FontStyle.Bold;st.richText=false;st.clipping=TextClipping.Clip;
 st.normal.textColor=color;GUI.Label(new Rect(x,y,350,28),s,st);}
 static bool Btn(float x,float y,float w,string s,bool primary=false){
 var r=new Rect(x,y,w,36);bool hover=r.Contains(Event.current.mousePosition);
 Fill(r,primary?(hover?new Color(1,.84f,.46f):gold):(hover?new Color(.25f,.31f,.39f):new Color(.15f,.195f,.25f)));
 var st=new GUIStyle(GUIStyle.none);st.fontSize=14;st.fontStyle=FontStyle.Bold;st.alignment=TextAnchor.MiddleCenter;
 st.normal.textColor=st.hover.textColor=st.active.textColor=primary?Color.black:Color.white;
 return GUI.Button(r,s,st);}
 public static void Draw(object p){
 plugin=p;
 var save=GUI.color;GUI.color=Color.white;
 if(details){
 if(GUI.Button(new Rect(16,4,370,30),"Назад   /   Быстрое меню"))details=false;
 Run("DrawMenu");if(Time.unscaledTime<until)GUI.Label(new Rect(18,640,370,28),notice);GUI.color=save;return;}
 float sc=Mathf.Min(1f,Screen.height/526f,Screen.width/415f);var old=GUI.matrix;
 GUI.matrix=Matrix4x4.Scale(new Vector3(sc,sc,1));
 GUI.BeginGroup(new Rect(16,38,390,472));
 Fill(new Rect(0,0,390,472),dark);Fill(new Rect(0,0,390,4),gold);
 Label(18,13,"БРИГАДА   /   0.4.9",18,gold);
 Label(218,15,"by Roskud",14,Color.white);
 if(Btn(330,11,43,"×"))Run("ToggleMenu");
 var id=Get<Steamworks.CSteamID>("_lobby");if(sample&&id!=Steamworks.CSteamID.Nil)Object.Destroy(sample);
 if(!Get<bool>("_steamReady"))Label(18,68,"Ожидание Steam…",16,Color.white);
 else if(id==Steamworks.CSteamID.Nil){
 Label(18,58,"Своя игра   ·   до 4 участников",15,Color.white);
 if(Btn(20,94,350,"Создать и пригласить через Steam",true)&&Time.unscaledTime>=wait){
 invite=true;wait=Time.unscaledTime+3;Run("HostLobby");Say("Создаём лобби…");}
 if(Btn(20,138,350,"Создать без приглашения")&&Time.unscaledTime>=wait){invite=false;wait=Time.unscaledTime+3;Run("HostLobby");}
 Label(18,204,"Присоединиться по ID",15,gold);
 code=GUI.TextField(new Rect(20,240,174,36),code,20);
 if(Btn(200,240,91,"Вставить")){
 string pasted=(GUIUtility.systemCopyBuffer??"").Trim();ulong value;
 if(LobbyCode.Parse(pasted,out value)){GUI.FocusControl(null);code=pasted;Say("ID вставлен. Нажми «Войти».");}
 else Say("Скопируй только номер лобби в Steam.");}
 if(Btn(297,240,73,"Войти")){ulong n;if(LobbyCode.Parse(code.Trim(),out n)&&Time.unscaledTime>=wait){invite=false;wait=Time.unscaledTime+2;Run("JoinLobby",new Steamworks.CSteamID(n));}else Say("Проверь ID лобби");}
 Label(18,294,"Или прими приглашение в Steam   ·   Shift + Tab",13,Color.white);
 if(Btn(20,328,sample?198:350,sample?titles[sampleTool]+"   /   Далее":"Примерка шахтёра   ·   45 сек"))Preview();
 if(sample){if(Btn(224,328,82,"Поворот"))sample.transform.Rotate(0,45,0);if(Btn(312,328,58,"Убрать"))Object.Destroy(sample);}
 }else{
 var members=Get<List<Steamworks.CSteamID>>("_members");var host=Get<Steamworks.CSteamID>("_host");
 Label(18,56,"Игроки   "+members.Count+"   /   "+Steamworks.SteamMatchmaking.GetLobbyMemberLimit(id),15,Color.white);
 if(Btn(20,90,350,"Пригласить через Steam",true))Invite(id);
 int row=0;foreach(var m in members){
 Label(19,139+row++*29,(m==host?"ХОСТ    ":"             ")+Steamworks.SteamFriends.GetFriendPersonaName(m),14,m==host?gold:Color.white);}
 if(Btn(20,269,350,"Скопировать ID    "+id.m_SteamID)){GUIUtility.systemCopyBuffer=id.m_SteamID.ToString();Say("ID скопирован");}
 if(Btn(20,315,174,"Синхронизация"))Run("Resync");
 if(Btn(202,315,168,"Выйти из лобби"))Run("LeaveLobby",(object)null);
 }
 string hint=Get<string>("_lastError")??"";
 if(id!=Steamworks.CSteamID.Nil){
 var game=GoldDigger.GameProgressManager.Instance;
 bool mismatch=Get<bool>("_levelMismatch"),hostHere=Get<Steamworks.CSteamID>("_host")==Get<Steamworks.CSteamID>("_self");
 if(mismatch)hint="Разные уровни. Перейди на уровень хоста.";
 else if(!hostHere&&!Get<bool>("_clientSynced"))hint="Синхронизация с хостом…";
 else if(game)hint="Собрано   "+game.CollectedCoins.ToString("N0")+"      Очки навыков   "+game.AvailableSkillPoints;
 }else if(hint=="")hint="У всех игроков должна быть одна версия мода.";
 Label(18,373,Time.unscaledTime<until?notice:hint,13,gold);
 if(Btn(20,412,350,"Список друзей и настройки"))details=true;
 GUI.EndGroup();GUI.matrix=old;GUI.color=save;
 }}


public static class LobbyRules {
 public static bool Accept(byte[] data,int len,Steamworks.CSteamID sender,Steamworks.CSteamID host,bool leader,bool field,bool mismatch){
 if(data==null||len<1||len>data.Length)return false;
 return Filter(data[0],sender==host,leader,field,mismatch);
 }
 public static bool Filter(byte kind,bool owner,bool leader,bool field,bool mismatch){
 switch(kind){
 case 14:return !leader&&owner;
 case 2:case 3:return !leader&&owner&&field;
 case 4:return leader&&field;
 case 7:case 8:case 12:return (leader||owner)&&!mismatch;
 case 5:case 9:case 13:return !mismatch;
 default:return true;
 }}
}
