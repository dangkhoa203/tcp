using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using test.Event;

namespace test.Model {
    public class TCPServer {
        private readonly TcpListener _listener;
        private bool _isRunning;
        public event EventHandler<ConnectionEventArgs> ClientConnected;
        public event EventHandler<DataReceivedEventArgs> DataReceive;
        public TCPServer(string Ip,int port) {
            _listener = new TcpListener(IPAddress.Parse(Ip), port);
        }

        public void Start() {
            _listener.Start();
            _isRunning = true;
            Console.WriteLine($"Threaded Server started on port {((IPEndPoint)_listener.LocalEndpoint).Port}...");

            while(_isRunning) {
                try {
                    // This blocks the current thread until a client connects
                    TcpClient client = _listener.AcceptTcpClient();
                    Console.WriteLine("Client connected!");

                    // Create a new thread to handle this specific client
                    Thread clientThread = new Thread(new ParameterizedThreadStart(HandleClient));
                    clientThread.IsBackground = true; // Ensures the thread closes if the app exits
                    clientThread.Start(client);
                }
                catch(Exception ex) {
                    if(_isRunning)
                        Console.WriteLine($"Server Error: {ex.Message}");
                }
            }
        }

        private void HandleClient(object obj) {
            TcpClient client = (TcpClient)obj;
            IPEndPoint remoteIpEndPoint = client.Client.RemoteEndPoint as IPEndPoint;
            ClientConnected(this, new ConnectionEventArgs($"{remoteIpEndPoint.Address}:{remoteIpEndPoint.Port}"));
            using(client)
            using(NetworkStream stream = client.GetStream()) {
                byte[] buffer = new byte[1024];
                int bytesRead= stream.Read(buffer, 0, buffer.Length);

                try {
                    while(bytesRead != 0) {
                        DataReceive(this, new DataReceivedEventArgs($"{remoteIpEndPoint.Address}:{remoteIpEndPoint.Port}", buffer, bytesRead));
                        bytesRead = stream.Read(buffer, 0, buffer.Length);
                    }
                }
                catch(Exception ex) {
                    Console.WriteLine($"Client Thread Error: {ex.Message}");
                }
            }
            Console.WriteLine("Client disconnected and thread exiting.");
        }

        public void Stop() {
            _isRunning = false;
            _listener.Stop();
        }
    }
}
