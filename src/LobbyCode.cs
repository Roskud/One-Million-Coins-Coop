public static class LobbyCode {
 public static bool Parse(string code, out ulong value) {
  value=0;
  if(string.IsNullOrEmpty(code)||code.Length>20)return false;
  foreach(char c in code)if(c<'0'||c>'9')return false;
  return ulong.TryParse(code,out value) && (value>>56)==1 && ((value>>52)&15)==8
   && (value & 0x4000000000000UL)!=0 && (uint)value!=0;
 }
}
