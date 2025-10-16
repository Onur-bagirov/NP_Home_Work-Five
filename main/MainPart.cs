using System.Net.Sockets;
using System.Net;
using System.Text;
using _User_One_.context;
using _User_One_.service;
namespace UserOne.main
{
    public class MainPart
    { 
        public static void Main(string username)
        {
            int localPort = 45680;
            int serverPort = 45678;

            Console.Clear();

            ConsoleDb DB = new ConsoleDb();
            UserService userservice = new UserService(DB);

            var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            socket.Bind(new IPEndPoint(IPAddress.Loopback, localPort));

            socket.SendTo(Encoding.UTF8.GetBytes("/join " + username), new IPEndPoint(IPAddress.Loopback, serverPort));
            Console.WriteLine($"[{username}] enter message : ");

            new Thread(() =>
            {
                byte[] buffer = new byte[1024];
                EndPoint ep = new IPEndPoint(IPAddress.Any, 0);

                while (true)
                {
                    int len = socket.ReceiveFrom(buffer, ref ep);
                    string msg = Encoding.UTF8.GetString(buffer, 0, len);

                    if (msg.Contains($"[{username}] :"))
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                    }
                    else if (msg.Contains("[SERVER] :"))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                    }

                    Console.WriteLine(msg);
                    Console.ResetColor();
                }
            })
            { IsBackground = true }.Start();

            while (true)
            {
                string msg = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(msg))
                {
                    socket.SendTo(Encoding.UTF8.GetBytes(msg), new IPEndPoint(IPAddress.Loopback, serverPort));
                }
            }
        }
    }
}
