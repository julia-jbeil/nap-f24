using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class Server
    {
        private TcpListener tcpListener;
        private bool isRunning;

        public Server(int port)
        {
            tcpListener = new TcpListener(IPAddress.Any, port);
        }

        public void Start()
        {
            try
            {
                tcpListener.Start();
                isRunning = true;
                Console.WriteLine("Server started. Listening for connections...");

                // Accept incoming connections asynchronously
                Task.Run(() => ListenForClientsAsync());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error starting server: " + ex.Message);
            }
        }

        public void Stop()
        {
            try
            {
                isRunning = false;
                tcpListener.Stop();
                Console.WriteLine("Server stopped.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error stopping server: " + ex.Message);
            }
        }

        private async Task ListenForClientsAsync()
        {
            while (isRunning)
            {
                try
                {
                    var client = await tcpListener.AcceptTcpClientAsync();
                    Console.WriteLine("Client connected.");

                    // Handle client connection in a separate task
                    Task.Run(() => HandleClientAsync(client));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error accepting client: " + ex.Message);
                }
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            try
            {
                var stream = client.GetStream();
                byte[] buffer = new byte[1024];

                while (isRunning)
                {
                    // Read data from client
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Console.WriteLine($"Received: {message}");

                    // Echo back the message
                    byte[] response = Encoding.UTF8.GetBytes($"Server: {message}");
                    await stream.WriteAsync(response, 0, response.Length);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error handling client: " + ex.Message);
            }
            finally
            {
                client.Close();
                Console.WriteLine("Client disconnected.");
            }
        }
    }
}
