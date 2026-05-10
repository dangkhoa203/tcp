using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using test.Model;

namespace test {
    internal class Program {
        static void Main(string[] args) {
            var test=new TCPServer("127.0.0.1",9000);
            test.ClientConnected += (o, e) => {
                Console.WriteLine(e.IpPort);
            };
            test.DataReceive += (o, e) => {
                string receivedData = Encoding.UTF8.GetString(e.Data,0,e.byteRead);
                Console.WriteLine($"{e.IpPort}: {receivedData}");
            };
            test.Start();
        }
    }
}
