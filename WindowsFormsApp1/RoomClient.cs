using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using NAudio.Wave;

namespace WindowsFormsApp1
{
    public class RoomClient
    {
        private TcpClient tcpClient;
        private NetworkStream networkStream;
        private readonly string sender="";
        private FilterInfoCollection videoDevices;
        private VideoCaptureDevice videoSource;
        private WaveInEvent audioSource;
        PictureBox pictureBoxVideo;
        public event Action<string, string> OnTextMessageReceived; // SenderName, MessageText
        public event Action<string, byte[]> OnVideoFrameReceived; // SenderName, FrameData
        public event Action<string, byte[]> OnAudioDataReceived;  // SenderName, AudioData

        public RoomClient(string sender, PictureBox pictureBoxVideo)
        {
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            this.sender = sender;
            this.pictureBoxVideo = pictureBoxVideo;
        }

        public async Task ConnectToServer(string ipAddress, int port)
        {
            tcpClient = new TcpClient();
            await tcpClient.ConnectAsync(ipAddress, port);
            networkStream = tcpClient.GetStream();

            _ = Task.Run(ReceiveData); // Start receiving server messages asynchronously
        }

        private async Task ReceiveData()
        {
            byte[] buffer = new byte[8192];
            while (tcpClient.Connected)
            {
                try
                {
                    int bytesRead = await networkStream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead > 0)
                    {
                        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        HandleServerMessage(message);
                        Console.WriteLine("message " + message);
                    }
                }
                catch
                {
                    // Handle disconnection gracefully
                    break;
                }
            }
        }

        private void HandleServerMessage(string message)
        {
            if (message.StartsWith("TEXT_MESSAGE:"))
            {
                string[] parts = message.Split(':');
                string senderName = parts[1];
                string messageText = parts[2];
                OnTextMessageReceived?.Invoke(senderName, messageText);
            }
            else if (message.StartsWith("VIDEO:"))
            {

                string senderName = message.Split(':')[1];
                string formatted = message.Split(':')[2];
                byte[] frameData = Convert.FromBase64String(formatted.Replace("\n", "").Replace("\r", "").Trim());

                OnVideoFrameReceived?.Invoke(senderName, frameData);
            }
            else if (message.StartsWith("AUDIO:"))
            {
                string senderName = message.Split(':')[1];

                byte[] audioData = Convert.FromBase64String(message.Split(':')[2]);
                OnAudioDataReceived?.Invoke(senderName, audioData);
            }
        }

        public async Task SendMessage(string message)
        {
            try
            {
                // Check if the client is connected
                if (tcpClient == null || !tcpClient.Connected)
                {
                    Console.WriteLine("Client is not connected. Attempting to reconnect...");
                    await ReconnectAsync();
                }

                // Check if the network stream is available
                if (networkStream == null)
                {
                    Console.WriteLine("Network stream is not available. Reinitializing...");
                    networkStream = tcpClient.GetStream();
                }

                // Send the message
                byte[] data = Encoding.UTF8.GetBytes(message);
                await networkStream.WriteAsync(data, 0, data.Length);
                Console.WriteLine("Message sent successfully.");
            }
            catch (IOException ex)
            {
                Console.WriteLine("IO error while sending message: " + ex.Message);
                await ReconnectAsync();
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Socket error: " + ex.Message);
                await ReconnectAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error: " + ex.Message);
            }
        }


        public void StartMediaStreaming()
        {
            // Start video streaming
            if (videoDevices.Count > 0)
            {
                videoSource = new VideoCaptureDevice(videoDevices[0].MonikerString);
                videoSource.NewFrame += (sender, eventArgs) =>
                {
                    try
                    {
                        // Clone the frame to avoid threading issues
                        using (var frame = (Bitmap)eventArgs.Frame.Clone())
                        {
                            // Update the local video image on the UI
                            if (pictureBoxVideo.InvokeRequired)
                            {
                                pictureBoxVideo.Invoke(new Action(() =>
                                {
                                    pictureBoxVideo.Image?.Dispose(); // Dispose of the previous image to avoid memory leaks
                                    pictureBoxVideo.Image = new Bitmap(frame);
                                }));
                            }
                            else
                            {
                                pictureBoxVideo.Image?.Dispose();
                                pictureBoxVideo.Image = new Bitmap(frame);
                            }

                            // Send the frame data to the server
                            byte[] frameData = BitmapToBytes(frame);
                            SendMediaData("VIDEO", frameData);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error processing video frame: {ex.Message}");
                    }
                };
                videoSource.Start();
            }

            // Start audio streaming
            audioSource = new WaveInEvent
            {
                WaveFormat = new WaveFormat(44100, 1)
            };
            audioSource.DataAvailable += (sender, e) =>
            {
                SendMediaData("AUDIO", e.Buffer);
            };
            audioSource.StartRecording();
        }


        private async void SendMediaData(string mediaType, byte[] data)
        {
            try
            {
                if (tcpClient == null || !tcpClient.Connected)
                {
                    Console.WriteLine("Client is not connected. Attempting to reconnect...");
                    await ReconnectAsync(); // Implement reconnection logic
                    if (!tcpClient.Connected)
                    {
                        Console.WriteLine("Reconnection failed. Cannot send data.");
                        return;
                    }
                }

                if (networkStream == null)
                {
                    networkStream = tcpClient.GetStream();
                }

                // Construct the JSON-like message
                string dataFrame = Convert.ToBase64String(data);
                string message = $"{{{mediaType}:{sender}:{dataFrame}}}"; // Assuming SenderName is a class-level variable

                // Convert the message to bytes and send
                byte[] messageBytes = Encoding.UTF8.GetBytes(message);
                await networkStream.WriteAsync(messageBytes, 0, messageBytes.Length);
                await SendMessage(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while sending media data: " + ex.Message);
            }
        }


        private byte[] BitmapToBytes(Bitmap bitmap)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }
        private async Task ReconnectAsync()
        {
            try
            {
                // Disconnect if already connected
                if (tcpClient != null)
                {
                    tcpClient.Close();
                }

                // Reinitialize the TcpClient and connect
                tcpClient = new TcpClient();
                await tcpClient.ConnectAsync("127.0.0.1", 300);
                networkStream = tcpClient.GetStream();
                Console.WriteLine("Reconnected to the server.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Reconnection failed: " + ex.Message);
            }
        }

        public void StopMediaStreaming()
        {
            videoSource?.SignalToStop();
            videoSource?.WaitForStop();
            audioSource?.StopRecording();
        }
    }
}
