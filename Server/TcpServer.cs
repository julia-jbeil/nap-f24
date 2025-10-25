using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    public class TcpServer
    {
        private TcpListener _tcpListener;
        private bool _isRunning;
        private Dictionary<string, Room> _rooms = new Dictionary<string, Room>();

        public TcpServer(int port)
        {
            _tcpListener = new TcpListener(IPAddress.Any, port);
        }

        public void Start()
        {
            _tcpListener.Start();
            _isRunning = true;
            Console.WriteLine("Server started. Waiting for clients...");
            Task.Run(() => ListenForClientsAsync());
        }

        private async Task ListenForClientsAsync()
        {
            while (_isRunning)
            {
                TcpClient client = await _tcpListener.AcceptTcpClientAsync();
                Console.WriteLine("Client connected.");
                Task.Run(() => HandleClientAsync(client));
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            string roomId = null;

            try
            {
                using (NetworkStream stream = client.GetStream())
                {
                    byte[] buffer = new byte[1024];

                    while (_isRunning)
                    {
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        if (bytesRead == 0) break;

                        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        string[] parts = message.Split(':');

                        switch (parts[0])
                        {
                            case "CREATE_ROOM":
                                roomId = Guid.NewGuid().ToString();
                                _rooms[roomId] = new Room { RoomId = roomId };
                                _rooms[roomId].Participants.Add(client);
                                Console.WriteLine($"Room {roomId} created.");
                                await SendToClientAsync(client, $"ROOM_CREATED:{roomId}");
                                break;

                            case "JOIN_ROOM":
                                roomId = parts[1];
                                if (_rooms.ContainsKey(roomId))
                                {
                                    _rooms[roomId].Participants.Add(client);
                                    Console.WriteLine($"Client joined room {roomId}.");
                                    await BroadcastMessageAsync(roomId, "USER_JOINED");
                                }
                                else
                                {
                                    await SendToClientAsync(client, "ERROR:Room does not exist.");
                                }
                                break;

                            case "TEXT_MESSAGE":
                                if (roomId != null && _rooms.ContainsKey(roomId))
                                {
                                    string sender = parts[1];
                                    string textMessage = parts[2];
                                    Console.WriteLine($"Message in room {roomId}: {textMessage}");
                                    await BroadcastMessageAsync(roomId, $"TEXT_MESSAGE:{sender}:{textMessage}");
                                }
                                break;

                            case "LEAVE_ROOM":
                                if (roomId != null && _rooms.ContainsKey(roomId))
                                {
                                    _rooms[roomId].Participants.Remove(client);
                                    Console.WriteLine($"Client left room {roomId}.");
                                    await BroadcastMessageAsync(roomId, "USER_LEFT");
                                }
                                break;



                            case "VIDEO":
                                if (roomId != null && _rooms.ContainsKey(roomId))
                                {
                                    try
                                    {
                                        // Parse binary data using the protocol: [MediaTypeLength (4 bytes)][MediaType][DataLength (4 bytes)][Data]
                                        using (var memoryStream = new MemoryStream(buffer))
                                        using (var reader = new BinaryReader(memoryStream))
                                        {
                                            // Read media type length
                                            int mediaTypeLength = reader.ReadInt32();
                                            // Read media type
                                            string mediaType = Encoding.UTF8.GetString(reader.ReadBytes(mediaTypeLength));
                                            // Read data length
                                            int dataLength = reader.ReadInt32();
                                            // Read the actual data
                                            byte[] videoData = reader.ReadBytes(dataLength);

                                            string sender = parts[1];

                                            // Broadcast the raw video data
                                            await BroadcastBinaryMessageAsync(roomId, mediaType, sender, videoData);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"Error processing VIDEO message: {ex.Message}");
                                    }
                                }
                                break;

                            case "AUDIO":
                                if (roomId != null && _rooms.ContainsKey(roomId))
                                {
                                    try
                                    {
                                        using (var memoryStream = new MemoryStream(buffer))
                                        using (var reader = new BinaryReader(memoryStream))
                                        {
                                            // Read media type length
                                            int mediaTypeLength = reader.ReadInt32();
                                            // Read media type
                                            string mediaType = Encoding.UTF8.GetString(reader.ReadBytes(mediaTypeLength));
                                            // Read data length
                                            int dataLength = reader.ReadInt32();
                                            // Read the actual data
                                            byte[] audioData = reader.ReadBytes(dataLength);

                                            string sender = parts[1];

                                            // Broadcast the raw audio data
                                            await BroadcastBinaryMessageAsync(roomId, mediaType, sender, audioData);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"Error processing AUDIO message: {ex.Message}");
                                    }
                                }
                                break;


                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error159: {ex.Message}  ");
            }
            finally
            {
                if (roomId != null && _rooms.ContainsKey(roomId))
                {
                    _rooms[roomId].Participants.Remove(client);
                }

                client.Close();
            }
        }

        private async Task BroadcastBinaryMessageAsync(string roomId, string mediaType, string sender, byte[] data)
        {
            if (_rooms.TryGetValue(roomId, out var room))
            {
                // Assuming room.Participants is the collection of clients
                foreach (var participant in _rooms[roomId].Participants)
                {
                    if (participant.Connected)
                    {
                        try
                        {
                            using (var networkStream = participant.GetStream())
                            {
                                // Construct the message: [MediaTypeLength][MediaType][SenderLength][Sender][DataLength][Data]
                                using (var memoryStream = new MemoryStream())
                                {
                                    // Write media type length and media type
                                    byte[] mediaTypeBytes = Encoding.UTF8.GetBytes(mediaType);
                                    memoryStream.Write(BitConverter.GetBytes(mediaTypeBytes.Length), 0, 4);
                                    memoryStream.Write(mediaTypeBytes, 0, mediaTypeBytes.Length);

                                    // Write sender length and sender
                                    byte[] senderBytes = Encoding.UTF8.GetBytes(sender);
                                    memoryStream.Write(BitConverter.GetBytes(senderBytes.Length), 0, 4);
                                    memoryStream.Write(senderBytes, 0, senderBytes.Length);

                                    // Write data length and data
                                    memoryStream.Write(BitConverter.GetBytes(data.Length), 0, 4);
                                    memoryStream.Write(data, 0, data.Length);

                                    // Send the message
                                    byte[] message = memoryStream.ToArray();
                                    await networkStream.WriteAsync(message, 0, message.Length);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error broadcasting to client: {ex.Message}");
                        }
                    }
                }
            }
        }


        private async Task SendBinaryToClientAsync(TcpClient client, byte[] data)
        {
            try
            {
                if (client.Connected)
                {
                    NetworkStream stream = client.GetStream();
                    await stream.WriteAsync(data, 0, data.Length);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending binary data to client: {ex.Message}");
            }
        }

        private async Task BroadcastMessageAsync(string roomId, string message)
        {
            if (!_rooms.ContainsKey(roomId)) return;

            foreach (var participant in _rooms[roomId].Participants)
            {
                await SendToClientAsync(participant, message);
            }
        }

        private async Task SendToClientAsync(TcpClient client, string message)
        {
            try
            {
                if (client.Connected)
                {
                    NetworkStream stream = client.GetStream();
                    byte[] data = Encoding.UTF8.GetBytes(message);
                    await stream.WriteAsync(data, 0, data.Length);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending message to client: {ex.Message}");
            }
        }
    }
}