using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

IPEndPoint ipEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8000);

using Socket serverSock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

try
{
    serverSock.Bind(ipEndPoint);
    serverSock.Listen(10);

    Console.WriteLine("--- СЕРВЕР TCP (ВАРІАНТ 8) ЗАПУЩЕНО ---");
    Console.WriteLine("Очікування підключень. Натисніть Ctrl+C для зупинки.");

    while (true)
    {
        using Socket clientSock = serverSock.Accept();

        IPEndPoint? remote = clientSock.RemoteEndPoint as IPEndPoint;
        Console.WriteLine($"\n[НОВЕ ПІДКЛЮЧЕННЯ]: {remote?.Address}");

        byte[] bufReceive = new byte[1024];
        int bytesReceived = clientSock.Receive(bufReceive);
        string message = Encoding.UTF8.GetString(bufReceive, 0, bytesReceived);

        Console.WriteLine($"Отримано повідомлення: \"{message}\"");
        Console.WriteLine("Імітація тривалої обробки (5 секунд)...");

        Thread.Sleep(5000);

        int count = message.ToLower().Count(c => c == 'a' || c == 'а');

        byte[] response = Encoding.UTF8.GetBytes(count.ToString());
        clientSock.Send(response);

        Console.WriteLine($"Результат ({count}) відправлено. Клієнт відключений.");

        clientSock.Shutdown(SocketShutdown.Both);
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Помилка: {ex.Message}");
}