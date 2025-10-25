using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TcpServer server = new TcpServer(300);
            server.Start();
      
            Console.WriteLine("Press any key to stop the server...");
            Console.ReadKey();
        }
    }
}
