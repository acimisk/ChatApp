using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Collections.Generic;

namespace ChatUyg
{
    public class ChatServer
    {
        private TcpListener tcpListener;
        private Thread tcpListenerThread;
        private List<TcpClient> connectedClients = new List<TcpClient>();

        public ChatServer()
        {
            // 13000 portunu kullan
            tcpListener = new TcpListener(IPAddress.Any, 14500);
            tcpListenerThread = new Thread(new ThreadStart(ListenForClients));
            tcpListenerThread.IsBackground = true;
            tcpListenerThread.Start();
        }

        private void ListenForClients()
        {
            try
            {
                tcpListener.Start();
                Console.WriteLine("Sunucu 8080 portunda dinliyor...");
                Console.WriteLine("Client'ların bağlanmasını bekliyor...");

                while (true)
                {
                    TcpClient client = tcpListener.AcceptTcpClient();
                    connectedClients.Add(client);
                    Console.WriteLine($"Yeni client bağlandı! Toplam client: {connectedClients.Count}");

                    Thread clientThread = new Thread(new ParameterizedThreadStart(HandleClient));
                    clientThread.IsBackground = true;
                    clientThread.Start(client);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Sunucu hatası: " + ex.Message);
            }
        }

        private void HandleClient(object client)
        {
            TcpClient tcpClient = (TcpClient)client;
            NetworkStream clientStream = tcpClient.GetStream();

            byte[] message = new byte[4096];
            int bytesRead;

            // Client'a hoş geldin mesajı gönder
            try
            {
                string welcomeMsg = "SUNUCU: Chat odasına hoş geldiniz!";
                byte[] welcomeBuffer = Encoding.UTF8.GetBytes(welcomeMsg);
                clientStream.Write(welcomeBuffer, 0, welcomeBuffer.Length);
                clientStream.Flush();
                Console.WriteLine("Hoş geldin mesajı gönderildi");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hoş geldin mesajı hatası: " + ex.Message);
            }

            while (true)
            {
                bytesRead = 0;

                try
                {
                    bytesRead = clientStream.Read(message, 0, 4096);
                    Console.WriteLine($"Sunucu: {bytesRead} byte alındı");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Sunucu okuma hatası: " + ex.Message);
                    break;
                }

                if (bytesRead == 0)
                {
                    Console.WriteLine("Client bağlantısı koptu");
                    break;
                }

                string receivedMessage = Encoding.UTF8.GetString(message, 0, bytesRead);
                Console.WriteLine($"Sunucuya gelen mesaj: '{receivedMessage}'");

                BroadcastMessage(receivedMessage, tcpClient);
            }

            connectedClients.Remove(tcpClient);
            tcpClient.Close();
            Console.WriteLine("Client bağlantısı sonlandırıldı");
        }

        private void BroadcastMessage(string message, TcpClient senderClient)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(message);

            foreach (TcpClient client in connectedClients.ToArray())
            {
                if (client != senderClient && client.Connected)
                {
                    try
                    {
                        NetworkStream stream = client.GetStream();
                        stream.Write(buffer, 0, buffer.Length);
                        stream.Flush();
                    }
                    catch
                    {
                        // Client bağlantısı kopmuş
                    }
                }
            }
        }


    }
}