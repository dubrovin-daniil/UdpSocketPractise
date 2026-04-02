using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    public class Program
    {
        private const int PORT = 5002;
        static private List<EndPoint> listEP = new List<EndPoint>();
        static private int randNum = new Random().Next(1, 100);

        static async Task Main(string[] args)
        {
            Socket server = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

            server.Bind(new IPEndPoint(IPAddress.Any, PORT));

            Console.WriteLine($"Server is running. Port {PORT}");

            byte[] buffer = new byte[1024];
            EndPoint clientEP = new IPEndPoint(IPAddress.Any, 0);

            while (true)
            {
                SocketReceiveFromResult received = await server.ReceiveFromAsync(buffer, SocketFlags.None, clientEP);
                clientEP = received.RemoteEndPoint;

                if (!listEP.Any(ep => ep.ToString() == clientEP.ToString()))
                {
                    listEP.Add(clientEP);
                    Console.WriteLine($"{clientEP} conected to the server!");
                }

                try 
                {
                    int number = Convert.ToInt32(Encoding.UTF8.GetString(buffer, 0, received.ReceivedBytes));
                    Console.WriteLine($"Number: {number} from client {clientEP}");

                    if (number == randNum)
                    {
                        byte[] reply = Encoding.UTF8.GetBytes($"Client with IP-PORT: {clientEP} win!");
                        foreach (var client in listEP)
                        {
                            await server.SendToAsync(reply, client);
                        }

                        await server.SendToAsync(Encoding.UTF8.GetBytes($"--ENDLOOP"), clientEP);

                        break;
                    }
                    else if (number > randNum)
                    {
                        byte[] reply = Encoding.UTF8.GetBytes($"Number: {number} greater");
                        await server.SendToAsync(reply, clientEP);
                    }
                    else if (number < randNum)
                    {
                        byte[] reply = Encoding.UTF8.GetBytes($"Number: {number} less");
                        await server.SendToAsync(reply, clientEP);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }
        }
    }
}
