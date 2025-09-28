using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Client
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Shared.LoggerConfig.Init();
            using var client = new TcpClient("127.0.0.1", 5000);
            var stream = client.GetStream();
            var message = Encoding.UTF8.GetBytes("PING");
            await stream.WriteAsync(message, 0, message.Length);
            Console.WriteLine("Sent: PING");
        }
    }
}