using System;
using System.Threading.Tasks;

namespace Worker
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Shared.LoggerConfig.Init();
            Console.WriteLine("Worker starting...");
            await Task.Delay(1000);
        }
    }
}