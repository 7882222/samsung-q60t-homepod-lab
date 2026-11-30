internal static class MuteShortcut {
 public static void Start(){
  var thread=new Thread(()=>{
   try {
    using var input=new FileStream("/dev/input/event5",FileMode.Open,FileAccess.Read,FileShare.ReadWrite);
    byte[] data=new byte[16];DateTime last=DateTime.MinValue;var held=new System.Diagnostics.Stopwatch();
    while(true){int got=0;while(got<16){int n=input.Read(data,got,16-got);if(n==0)return;got+=n;}
     int type=BitConverter.ToUInt16(data,8),code=BitConverter.ToUInt16(data,10),value=BitConverter.ToInt32(data,12);
     if(type==1&&code==213&&value==1)held.Restart();
     if(type==1&&code==213&&value==0&&held.IsRunning&&held.ElapsedMilliseconds>=1800&&(DateTime.UtcNow-last).TotalSeconds>2){
      held.Reset();
      last=DateTime.UtcNow;File.WriteAllText("/tmp/q60-homepod-run/open-panel","1");Console.WriteLine("LONG_MUTE_EVENT");
     }
    }
   }catch(Exception e){Console.WriteLine("SHORTCUT_ERROR="+e.Message);}
  });thread.IsBackground=true;thread.Start();
 }
}
