using System.Net;
using System.Net.Sockets;

//IPAddress address = new IPAddress(new byte[] { 127, 0, 0, 1 });

//IPAddress.TryParse("127.0.0.1", out IPAddress? address);

IPAddress addressLocal = IPAddress.Loopback;
IPAddress addressAny = IPAddress.Any;

IPEndPoint endPointLocal = new IPEndPoint(addressLocal, 8000);



UriBuilder builder = new UriBuilder();
builder.Scheme = "https";
builder.Host = "localhost";
builder.Port = 5000;
builder.Path = "home/about";
builder.Query = "name=Bobby&age=25";
builder.Fragment = "info";

Uri myUri = builder.Uri;
Console.WriteLine(myUri);

var yandexEntry = await Dns.GetHostEntryAsync("yandex.ru");
Console.WriteLine(yandexEntry.HostName);
foreach(var ip in yandexEntry.AddressList)
    Console.WriteLine($"\t{ip}");

using (Socket socket = new Socket(
    AddressFamily.InterNetwork,
    SocketType.Stream,
    ProtocolType.Tcp))
{

}


