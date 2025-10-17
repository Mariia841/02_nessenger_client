using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;

namespace _02_ServerApp
{
    
    internal class Program
    {
        List<IPEndPoint> addresses = new List<IPEndPoint>();
        static void Main(string[] args)
        {
            IPEndPoint clientEndPoint = null;
            int port = 4040;
            const string JOIN_CMD = "$<join>";
            UdpClient udbClient = new UdpClient(4040);
            

            while (true)
            { 
             byte [] data = udbClient.Receive(ref clientEndPoint);
            string messege = Encoding.UTF8.GetString(data);
            Console.WriteLine($"Message {messege} From {clientEndPoint}");
                switch (messege)
                {
                    case JOIN_CMD:
                        members.Add(clientEndPoint);
                        Console.WriteLine("Member was added");
                        break;

                    default:
                        break;


                }

            }
            

               
        }
    }
}
