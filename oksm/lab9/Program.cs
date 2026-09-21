using System;
using System.Collections.Generic;
using System.Text;

namespace MSP_protocol.MSP
{

    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("server | client");
                return;
            }

            if (args[0] == "server")
                Server.Run();

            if (args[0] == "client")
                Client.Run();
        }
    }
}