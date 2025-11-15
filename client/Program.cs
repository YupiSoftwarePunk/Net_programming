using System.IO;
using System.Net.Sockets;
using System.Text;

namespace NetProgramming1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TcpClient tcpClient = null;

            try
            {
                tcpClient = new TcpClient();
                tcpClient.Connect("192.168.31.146", 8080);

                Console.WriteLine("Клиент подключился к серверу");

                NetworkStream stream = tcpClient.GetStream();

                Thread receiveThread = new Thread(() => ReceiveMessages(stream));
                receiveThread.Start();

                SendMessages(stream);

                receiveThread.Join();
                stream.Close();
                tcpClient.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка на клиенте: {ex.Message}");
            }
            finally
            {
                tcpClient?.Close();
            }
        }



        static void ReceiveMessages(Stream stream)
        {
            byte[] buffer = new byte[1024];
            try
            {
                while (true)
                {
                    int reader = stream.Read(buffer, 0, buffer.Length);

                    if (reader == 0)
                    {
                        break;
                    }

                    string message = Encoding.UTF8.GetString(buffer, 0, reader);
                    Console.WriteLine($"[Клиент] Сообщение от сервера получено: {message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"!! Ошибка при приеме сообщения (клиент): {ex.Message}");
            }
        }


        static void SendMessages(Stream stream)
        {
            try
            {
                while (true)
                {
                    string message = Console.ReadLine();

                    if (message == null)
                    {
                        break;
                    }

                    byte[] data = Encoding.UTF8.GetBytes(message);
                    stream.Write(data, 0, data.Length);

                    if (message.ToLower() == "exit")
                    {
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"!! Ошибка при отправке сообщения (клиент): {ex.Message}");
            }
        }
    }
}
