using AirplayFox.Protocol;
internal static class LivePcm {
 public static void Send(RaopAudioSender sender,string path) {
  using var input=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite);
  byte[] block=new byte[1920],packet=new byte[RaopAudioContext.PacketSize];
  int fill=0,peak=0;long frames=0,clipped=0;
  int seconds=20;
  if(int.TryParse(Environment.GetEnvironmentVariable("Q60_AIRPLAY_SECONDS"),out int configured) && configured>=0 && configured<=3600)seconds=configured;
  string? stop=Environment.GetEnvironmentVariable("Q60_AIRPLAY_STOP_FILE");
  while((seconds==0 || frames<44100L*seconds) && (string.IsNullOrEmpty(stop)||!File.Exists(stop))) {
   int got=0;while(got<block.Length){int n=input.Read(block,got,block.Length-got);if(n==0){Console.WriteLine("LIVE_EOF frames="+frames);return;}got+=n;}
   for(int j=0;j<441;j++) {
    double position=j*48000.0/44100;int k=(int)position;double fraction=position-k;
    for(int channel=0;channel<2;channel++) {
     int a=k*4+channel*2,b=a+4;
     int x=(short)(block[a]|block[a+1]<<8),y=(short)(block[b]|block[b+1]<<8);
     peak=Math.Max(peak,Math.Abs(x));
     double value=2*(x+(y-x)*fraction);
     if(value>24000||value< -24000)clipped++;
     short sample=(short)Math.Round(Math.Max(-24000,Math.Min(24000,value)));
     packet[fill++]=(byte)(sample>>8);packet[fill++]=(byte)sample;
    }
    frames++;
    if(fill==packet.Length){sender.SendPacket(packet);fill=0;}
   }
  }
  if(fill>0){Array.Clear(packet,fill,packet.Length-fill);sender.SendPacket(packet);}
  Console.WriteLine("LIVE_COMPLETE frames="+frames+" peak="+peak+" limited_samples="+clipped);
 }
}
