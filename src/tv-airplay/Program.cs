using System.Diagnostics;
using System.Net;
using AirplayFox;
using AirplayFox.Protocol;
class Program {
 static int Main(string[] args) {
  var path=Environment.GetEnvironmentVariable("Q60_AIRPLAY_LOG");
  if(!string.IsNullOrEmpty(path)){var writer=new StreamWriter(path){AutoFlush=true};Console.SetOut(writer);Console.SetError(writer);}
  Console.WriteLine("START "+DateTime.UtcNow.ToString("o"));
  var dllDir=Path.GetDirectoryName(typeof(Program).Assembly.Location)!;
  AppDomain.CurrentDomain.AssemblyResolve += (sender,e) => {var name=new System.Reflection.AssemblyName(e.Name).Name;var p=Path.Combine(dllDir,name+".dll");return File.Exists(p)?System.Reflection.Assembly.Load(File.ReadAllBytes(p)):null;};
  try {Run(args).GetAwaiter().GetResult();return 0;}catch(Exception e){Console.WriteLine(e.ToString());return 1;}
 }
 static async Task Run(string[] args){
  if(args.Length==0||args[0]=="--selftest"){
   var key=Compat.RandomBytes(32);var c=new AirplayFox.Protocol.Crypto.Chacha20Cipher(key,key);var b=new byte[]{1,2,3};if(!c.Decrypt(c.Encrypt(b)).SequenceEqual(b))throw new Exception("Crypto roundtrip");
   var plist=Plist.Decode(Plist.Encode(new Dictionary<string,object>{{"test",42}}));if(Convert.ToInt32(plist["test"])!=42)throw new Exception("Plist roundtrip");
   var fixedKey=Enumerable.Range(0,32).Select(i=>(byte)i).ToArray();
   var fixedPcm=Enumerable.Range(0,RaopAudioContext.PacketSize).Select(i=>(byte)i).ToArray();
   var alac=RaopAudioSender.EncodeAlac(fixedPcm);
   var fixedCipher=new AirplayFox.Protocol.Crypto.Chacha20Cipher(fixedKey,fixedKey);
   Console.WriteLine("ALAC_VECTOR="+Compat.ToHexString(alac));
   Console.WriteLine("CIPHER_VECTOR="+Compat.ToHexString(fixedCipher.Encrypt(alac,aad:new byte[]{1,2,3,4,5,6,7,8})));
   Console.WriteLine("SELFTEST_OK");return;
  }
  var host=args[0];if(!IPAddress.TryParse(host,out var ip))throw new Exception("IP required");
  byte[]? clip=null;
  if(args.Length>2 && args[1]=="--pcm48") {
   var raw=File.ReadAllBytes(args[2]);
   long sumSquares=0;int peak=0;
   for(int q=0;q+1<raw.Length;q+=2){int v=(short)(raw[q]|raw[q+1]<<8);sumSquares+=(long)v*v;peak=Math.Max(peak,Math.Abs(v));}
   double rms=Math.Sqrt(sumSquares/(double)Math.Max(1,raw.Length/2));
   double gain=peak>0?Math.Min(2.0,24000.0/peak):1.0;
   Console.WriteLine("PCM_PEAK="+peak+" PCM_RMS="+rms.ToString("F2")+" GAIN="+gain.ToString("F2"));
   int inputFrames=raw.Length/4;
   int count=(int)((inputFrames-1)*44100L/48000);
   if(count<=0)throw new Exception("Empty PCM capture");
   clip=new byte[count*4];
   for(int j=0;j<count;j++) {
    double pos=j*48000.0/44100;int k=(int)pos;double f=pos-k;
    for(int channel=0;channel<2;channel++) {
     int a=k*4+channel*2,b=a+4;
     short x=(short)(raw[a]|raw[a+1]<<8),y=(short)(raw[b]|raw[b+1]<<8);
     short value=(short)Math.Round((x+(y-x)*f)*gain);
     clip[j*4+channel*2]=(byte)(value>>8);clip[j*4+channel*2+1]=(byte)value;
    }
   }
   Console.WriteLine("PCM_FRAMES="+count);
   int repeats=Math.Max(1,(int)Math.Ceiling(12.0*44100/count));
   var repeated=new byte[clip.Length*repeats];
   for(int r=0;r<repeats;r++)Buffer.BlockCopy(clip,0,repeated,r*clip.Length,clip.Length);
   clip=repeated;
  }
  using var session=new AirplaySession();
  session.Died += reason => {
   Console.WriteLine("SESSION_LOST="+reason);
   var stop=Environment.GetEnvironmentVariable("Q60_AIRPLAY_STOP_FILE");
   if(!string.IsNullOrEmpty(stop))File.WriteAllText(stop,"reconnect");
  };
  int latency=1500;
  if(int.TryParse(Environment.GetEnvironmentVariable("Q60_AIRPLAY_LATENCY_MS"),out int requested) && requested>=5 && requested<=2000)latency=requested;
  Console.WriteLine("LATENCY_MS="+latency);
  var start=session.StartAsync(new AirplayDevice(ip,7000),new SessionOptions(latency,50));
  var sender=await start.WaitAsync(TimeSpan.FromSeconds(20));Console.WriteLine("STREAMING_FROM="+Environment.MachineName);
  if(args.Length>2 && args[1]=="--live48") {
   using var volumeCts=new CancellationTokenSource();
   MuteShortcut.Start();
   var controlTask=BalanceControl.Run(volumeCts.Token);
   var volumeTask=FollowVolume(session,volumeCts.Token);
   try {LivePcm.Send(sender,args[2]);} finally {volumeCts.Cancel();await volumeTask;await controlTask;}
   await Task.Delay(2000);await session.SetVolumeAsync(15);await session.StopAsync();Console.WriteLine("STREAM_COMPLETE");return;
  }
  var watch=Stopwatch.StartNew();var packet=new byte[RaopAudioContext.PacketSize];long frame=0;
  while(clip!=null ? frame*4<clip.Length : watch.Elapsed.TotalSeconds<10){
   if(clip!=null) {
    Array.Clear(packet,0,packet.Length);
    int remaining=(int)Math.Min(packet.Length,clip.Length-frame*4);
    Buffer.BlockCopy(clip,(int)frame*4,packet,0,remaining);frame+=352;
   } else for(int i=0;i<352;i++,frame++){short sample=(short)(Math.Sin(2*Math.PI*440*frame/44100)*8000);int o=i*4;packet[o]=(byte)(sample>>8);packet[o+1]=(byte)sample;packet[o+2]=packet[o];packet[o+3]=packet[o+1];}
   sender.SendPacket(packet);
   var delay=frame*1000.0/44100-watch.Elapsed.TotalMilliseconds;if(delay>1)await Task.Delay((int)delay);
  }
  Console.WriteLine("FRAMES_SENT="+frame);await Task.Delay(2000);await session.SetVolumeAsync(15);await session.StopAsync();Console.WriteLine("STREAM_COMPLETE");
 }
 static async Task FollowVolume(AirplaySession session,CancellationToken token) {
  string? path=Environment.GetEnvironmentVariable("Q60_AIRPLAY_VOLUME_FILE");
  if(string.IsNullOrEmpty(path))return;
  int previous=50;
  while(!token.IsCancellationRequested) {
   try {
    if(File.Exists(path) && int.TryParse(File.ReadAllText(path).Trim(),out int value) && value>=0 && value<=70 && (value==0?0:Math.Max(1,Math.Min(70,value+BalanceControl.Offset)))!=previous) {
     value=value==0?0:Math.Max(1,Math.Min(70,value+BalanceControl.Offset));
     var update=session.SetVolumeAsync(value);if(await Task.WhenAny(update,Task.Delay(3000))!=update)throw new TimeoutException("Volume response");await update;previous=value;Console.WriteLine("REMOTE_VOLUME="+value);
    }
    await Task.Delay(400,token);
   } catch(OperationCanceledException){return;} catch(Exception e){Console.WriteLine("VOLUME_ERROR="+e.Message);session.RaiseDied(e.Message);return;}
  }
 }

}
