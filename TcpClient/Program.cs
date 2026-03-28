using System.Net;
using System.Net.Sockets;
using System.Text;

IPAddress ipServ = IPAddress.Parse("127.0.0.1");
IPEndPoint ipEndP = new IPEndPoint(ipServ, 8000);

using Socket cliSock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

try
{
    cliSock.Connect(ipEndP);
    Console.Write("Введіть повідомлення для сервера: ");

    string message = Console.ReadLine() ?? "";

    byte[] pack = Encoding.UTF8.GetBytes(message);
    cliSock.Send(pack);

    byte[] bufResponse = new byte[256];
    int bytes = cliSock.Receive(bufResponse);
    string result = Encoding.UTF8.GetString(bufResponse, 0, bytes);

    Console.WriteLine($"Сервер нарахував літер 'а': {result}");
}
catch (Exception ex)
{
    Console.WriteLine($"Помилка клієнта: {ex.Message}");
}

Console.WriteLine("Для виходу натисніть будь-яку клавішу...");
Console.ReadKey();