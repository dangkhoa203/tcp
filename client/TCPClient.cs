using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace test1.Model {
    public class TCPClient {
        private TcpClient _client;
        private NetworkStream _stream;
        private bool _isConnected;

        public void Connect(string ipAddress, int port) {
            try {
                _client = new TcpClient(ipAddress, port);
                _stream = _client.GetStream();
                _isConnected = true;

                Console.WriteLine("Connected to server. Type your message and press Enter.");

                // Start a separate thread to listen for incoming messages from the server
                Thread receiveThread = new Thread(ReceiveData);
                receiveThread.IsBackground = true;
                receiveThread.Start();
            }
            catch(Exception ex) {
                Console.WriteLine($"Connection error: {ex.Message}");
            }
        }

        public void Send(string message) {
            if(_isConnected && _stream != null) {
                try {
                    byte[] data = Encoding.UTF8.GetBytes(message);
                    _stream.Write(data, 0, data.Length);
                }
                catch(Exception ex) {
                    Console.WriteLine($"Send error: {ex.Message}");
                    Disconnect();
                }
            }
        }

        private void ReceiveData() {
            byte[] buffer = new byte[1024];
            try {
                while(_isConnected) {
                    int bytesRead = _stream.Read(buffer, 0, buffer.Length);
                    if(bytesRead == 0)
                        break; // Server closed connection

                    string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Console.WriteLine($"\n[Server]: {response}");
                    Console.Write("> "); // Keep the prompt looking clean
                }
            }
            catch(Exception ex) {
                if(_isConnected)
                    Console.WriteLine($"Receive error: {ex.Message}");
            }
            finally {
                Disconnect();
            }
        }

        public void Disconnect() {
            _isConnected = false;
            _stream?.Close();
            _client?.Close();
            Console.WriteLine("Disconnected from server.");
        }
    }
}
