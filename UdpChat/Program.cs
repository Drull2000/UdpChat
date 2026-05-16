using System.Net;
using System.Net.Sockets;
using System.Text;

namespace UdpChat
{
    public class Program
    {
        private static object lockObj = new();

        private static ConsoleColor errorColor = ConsoleColor.Red;
        private static ConsoleColor localColor = ConsoleColor.DarkBlue;

        public static int LocalPort { get; private set; }
        public static IPAddress remoteIp { get; private set; }
        public static int RemotePort { get; private set; }

        static void Main(string[] args)
        {
            Console.Write("Enter your remote IP: ");
            string remoteIpStr = Console.ReadLine() ?? "127.0.0.1";
            remoteIp = IPAddress.Parse(remoteIpStr);

            Console.Write("Enter remote port: ");
            RemotePort = Int32.Parse(Console.ReadLine() ?? "5001");

            Console.Write("Enter local port: ");
            LocalPort = Int32.Parse(Console.ReadLine() ?? "5000");

            Console.Write("Enter username: ");
            string username = Console.ReadLine() ?? "User";

            Console.Write("Enter your color (Red, Green, Yellow...): ");
            string color = Console.ReadLine() ?? "White";

            _ = Task.Run(ReceiveData);

            Console.WriteLine("Chat started!");
            Console.WriteLine("Write messages below:");
            Console.WriteLine();

            while (true)
            {
                lock (lockObj)
                {
                    Console.ForegroundColor = localColor;
                }

                string message = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(message))
                    continue;

                string fullMessage = $"{username}|{color}|{message}";

                SendData(fullMessage);

                lock (lockObj)
                {
                    Console.ResetColor();
                }
            }
        }

        private static void SendData(string data)
        {
            try
            {
                using UdpClient uClient = new UdpClient();

                IPEndPoint ipEnd = new IPEndPoint(remoteIp, RemotePort);

                byte[] bytes = Encoding.UTF8.GetBytes(data);

                uClient.Send(bytes, bytes.Length, ipEnd);
            }
            catch (SocketException sockEx)
            {
                lock (lockObj)
                {
                    Console.ForegroundColor = errorColor;
                    Console.WriteLine("Socket error: " + sockEx.Message);
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                lock (lockObj)
                {
                    Console.ForegroundColor = errorColor;
                    Console.WriteLine("Error: " + ex.Message);
                    Console.ResetColor();
                }
            }
        }

        private static void ReceiveData()
        {
            try
            {
                using UdpClient client = new UdpClient(LocalPort);

                while (true)
                {
                    IPEndPoint remoteEp = new IPEndPoint(IPAddress.Any, 0);

                    byte[] data = client.Receive(ref remoteEp);

                    string fullMessage = Encoding.UTF8.GetString(data);

                    string[] parts = fullMessage.Split('|');

                    if (parts.Length != 3)
                        continue;

                    string username = parts[0];
                    string colorName = parts[1];
                    string message = parts[2];

                    ConsoleColor msgColor = ConsoleColor.White;

                    Enum.TryParse(colorName, true, out msgColor);

                    lock (lockObj)
                    {
                        Console.ForegroundColor = msgColor;

                        Console.WriteLine($"[{username}]: {message}");

                        Console.ResetColor();
                    }
                }
            }
            catch (Exception ex)
            {
                lock (lockObj)
                {
                    Console.ForegroundColor = errorColor;
                    Console.WriteLine(ex.ToString());
                    Console.ResetColor();
                }
            }
        }
    }
}