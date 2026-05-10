using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using test1.Model;

namespace test1 {
    internal class Program {
        static void Main(string[] args) {
            var test = new TCPClient();
            test.Connect("127.0.0.1",9000);
            while(true) {
                var message=Console.ReadLine();
                if(message == "0") {
                    break;
                }

                test.Send(message);
            }

            Console.ReadLine();
        }
    }
}
