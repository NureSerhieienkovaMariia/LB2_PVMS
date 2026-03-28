using System.Net;
using System.Net.Sockets;
using System.Text;

IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8000);

using Socket udpClient = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

try
{
    Console.Write("Введіть повідомлення для UDP сервера: ");
    string message = Console.ReadLine() ?? "";

    byte[] data = Encoding.UTF8.GetBytes(message);
    udpClient.SendTo(data, serverEndPoint);

    byte[] buffer = new byte[256];
    EndPoint sender = new IPEndPoint(IPAddress.Any, 0);
    int bytes = udpClient.ReceiveFrom(buffer, ref sender);

    string result = Encoding.UTF8.GetString(buffer, 0, bytes);
    Console.WriteLine($"Сервер (UDP) нарахував літер 'а': {result}");
}
catch (Exception ex)
{
    Console.WriteLine($"Помилка UDP клієнта: {ex.Message}");
}

Console.WriteLine("Натисніть будь-яку клавішу...");
Console.ReadKey();