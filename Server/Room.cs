using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    internal  class Room
    {
        public string RoomId { get; set; }
        public List<TcpClient> Participants { get; set; } = new List<TcpClient>();
    }
}
