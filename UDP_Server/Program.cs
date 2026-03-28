using System.Net;
using System.Net.Sockets;
using System.Text;

IPEndPoint ipEndPoint = new IPEndPoint(IPAddress.Any, 8000);

using Socket udpServer = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

try
{
    udpServer.Bind(ipEndPoint);
    Console.WriteLine("--- СЕРВЕР UDP (ВАРІАНТ 8) ЗАПУЩЕНО ---");

    while (true)
    {
        byte[] buffer = new byte[1024];
        EndPoint remoteClient = new IPEndPoint(IPAddress.Any, 0);

        int bytesReceived = udpServer.ReceiveFrom(buffer, ref remoteClient);
        string message = Encoding.UTF8.GetString(buffer, 0, bytesReceived);

        Console.WriteLine($"\n[ОТРИМАНО ВІД {remoteClient}]: {message}");

        Thread.Sleep(5000);

        int count = message.ToLower().Count(c => c == 'a' || c == 'а');

        byte[] response = Encoding.UTF8.GetBytes(count.ToString());
        udpServer.SendTo(response, remoteClient);

        Console.WriteLine($"Результат ({count}) відправлено назад.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Помилка UDP сервера: {ex.Message}");
}