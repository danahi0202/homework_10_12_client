using System.Net;
using System.Net.Sockets;
using System.Text;

var udp = new UdpClient();
udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
udp.Client.Bind(new IPEndPoint(IPAddress.Any, 11000));

Console.WriteLine("waiting for a message ...");
while (true)
{
    var from = new IPEndPoint(IPAddress.Any, 0);
    byte[] data = udp.Receive(ref from);
    Console.WriteLine($"[{from.Address}] {Encoding.UTF8.GetString(data)}");
}