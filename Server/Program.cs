using System;
using System.Threading.Tasks;

namespace Server
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Shared.LoggerConfig.Init();
            Console.WriteLine("Server starting...");
            var listener = new TCPListener();
            await listener.StartAsync(5000);
        }
    }
}