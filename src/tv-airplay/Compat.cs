using System.Net;
using System.Security.Cryptography;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Parameters;
namespace System.Runtime.CompilerServices { internal static class IsExternalInit {} }
namespace AirplayFox {
public sealed record AirplayDevice(IPAddress Address,int Port);
public static class Log {
 public static void Debug(string s)=>Console.WriteLine(s);
 public static void Warn(string s)=>Console.WriteLine(s);
}
public static class Compat {
 public static readonly Random Random=new Random();
 public static long NextInt64()=>(long)Random.Next()<<32 | (uint)Random.Next();
 public static byte[] RandomBytes(int n) {var b=new byte[n];using(var r=RandomNumberGenerator.Create())r.GetBytes(b);return b;}
 public static string ToHexString(byte[] b)=>BitConverter.ToString(b).Replace("-","");
 public static byte[] FromHexString(string s) {var b=new byte[s.Length/2];for(int i=0;i<b.Length;i++)b[i]=Convert.ToByte(s.Substring(i*2,2),16);return b;}
 public static byte[] Hkdf(byte[] secret,int n,byte[] salt,byte[] info) {var g=new HkdfBytesGenerator(new Sha512Digest());g.Init(new HkdfParameters(secret,salt,info));var b=new byte[n];g.GenerateBytes(b,0,n);return b;}
 public static async Task<T> WaitAsync<T>(this Task<T> task,TimeSpan timeout) {if(await Task.WhenAny(task,Task.Delay(timeout))!=task)throw new TimeoutException();return await task;}
}
}
