using System.Net;
using System.Net.Sockets;
using System.Text;
internal static class BalanceControl {
 public static int Offset=0;
 const string Dir="/tmp/q60-homepod-run/";
 public static async Task Run(CancellationToken token) {
  var listener=new TcpListener(IPAddress.Loopback,18765);listener.Start();
  using var registration=token.Register(()=>listener.Stop());
  try {while(!token.IsCancellationRequested){
   using var client=await listener.AcceptTcpClientAsync();
   using var stream=client.GetStream();var bytes=new byte[4096];
   var read=stream.ReadAsync(bytes,0,bytes.Length);if(await Task.WhenAny(read,Task.Delay(2000,token))!=read)continue;
   int n=await read;string request=Encoding.ASCII.GetString(bytes,0,n);string path=request.Split(' ').ElementAtOrDefault(1)??"";
   if(path=="/panel"){
    string flag=Dir+"show-panel";
    string answer=File.Exists(flag)?"1":"0";if(answer=="1")File.Delete(flag);
    string reply="HTTP/1.1 200 OK\r\nAccess-Control-Allow-Origin: *\r\nContent-Length: 1\r\nConnection: close\r\n\r\n"+answer;
    var encoded=Encoding.ASCII.GetBytes(reply);await stream.WriteAsync(encoded,0,encoded.Length);continue;
   }
   bool valid=path=="/state";
   if(path.StartsWith("/set?field=")){
    var args=path.Substring(11).Split('&');
    if(args.Length==2 && args[1].StartsWith("value=") && int.TryParse(args[1].Substring(6),out int value)){
     string field=args[0];int max=field=="tv"?100:field=="hp"?70:1;
     if((field=="tv"||field=="hp"||field=="tvmute"||field=="hpmute")&&value>=0&&value<=max){
      string target=Dir+"request-"+field;File.WriteAllText(target+".new",value.ToString());
      if(File.Exists(target))File.Delete(target);File.Move(target+".new",target);valid=true;
     }
    }
   }
   string body=valid&&File.Exists(Dir+"state")?File.ReadAllText(Dir+"state"):"{}";
   string response="HTTP/1.1 "+(valid?"200 OK":"400 Bad Request")+"\r\nAccess-Control-Allow-Origin: *\r\nContent-Type: application/json\r\nContent-Length: "+Encoding.UTF8.GetByteCount(body)+"\r\nConnection: close\r\n\r\n"+body;
   var output=Encoding.UTF8.GetBytes(response);await stream.WriteAsync(output,0,output.Length);
  }}catch(Exception e) {if(!token.IsCancellationRequested)Console.WriteLine("CONTROL_ERROR="+e.Message);}finally{listener.Stop();}
 }
}
