using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
namespace ChatUyg
{
    public partial class ChatForm : Form
    {
        private TcpClient tcpClient;
        private NetworkStream clientStream;
        private Thread receiveThread;

        public ChatForm()
        {
            InitializeComponent();
            InitializeEventHandlers();
            ConnectToServer();
        }

        private void InitializeEventHandlers()
        {
            this.btnSend.Click += BtnSend_Click;
            this.txtMessage.KeyPress += TxtMessage_KeyPress;
            this.FormClosing += ChatForm_FormClosing;
        }

        private void ConnectToServer()
        {
            try
            {
                Thread.Sleep(1000);
                tcpClient = new TcpClient();

                // Kullanıcıdan IP istesin
                string serverIP = Microsoft.VisualBasic.Interaction.InputBox(
                    "Sunucu IP'sini gir:", "Chat Bağlantısı", "192.168.1.35", -1, -1);

                if (string.IsNullOrEmpty(serverIP))
                {
                    MessageBox.Show("IP girilmedi! Localhost'a bağlanılıyor...");
                    serverIP = "127.0.0.1";
                }

                tcpClient.Connect(serverIP, 14500);
                clientStream = tcpClient.GetStream();

                receiveThread = new Thread(new ThreadStart(ReceiveMessages));
                receiveThread.IsBackground = true;
                receiveThread.Start();

                lstMessages.Items.Add($"{serverIP} sunucusuna bağlandı!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bağlantı hatası: {ex.Message}\n\nIP'yi ve WiFi bağlantını kontrol et!");
            }
        }

        private void ReceiveMessages()
        {
            byte[] message = new byte[4096];
            int bytesRead;

            while (true)
            {
                bytesRead = 0;

                try
                {
                    if (clientStream != null && clientStream.CanRead)
                    {
                        bytesRead = clientStream.Read(message, 0, 4096);
                        Console.WriteLine($"Alınan byte: {bytesRead}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Okuma hatası: " + ex.Message);
                    break;
                }

                if (bytesRead == 0)
                {
                    Console.WriteLine("Bağlantı koptu!");
                    break;
                }

                string receivedMessage = Encoding.UTF8.GetString(message, 0, bytesRead);
                Console.WriteLine($"Alınan mesaj: {receivedMessage}");

                // UI thread'inde mesajı göster
                this.Invoke(new Action(() =>
                {
                    lstMessages.Items.Add(receivedMessage);
                    lstMessages.SelectedIndex = lstMessages.Items.Count - 1;
                }));
            }
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            SendMessage();
        }

        private void TxtMessage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SendMessage();
                e.Handled = true;
            }
        }

        private void SendMessage()
        {
            if (!string.IsNullOrEmpty(txtMessage.Text) && tcpClient != null && tcpClient.Connected)
            {
                try
                {
                    string message = $"{txtUsername.Text}: {txtMessage.Text}";
                    byte[] buffer = Encoding.UTF8.GetBytes(message);

                    Console.WriteLine($"Gönderilen mesaj: {message}");
                    Console.WriteLine($"Buffer uzunluğu: {buffer.Length}");

                    clientStream.Write(buffer, 0, buffer.Length);
                    clientStream.Flush();

                    // Kendi mesajını da listeye ekle
                    lstMessages.Items.Add(message);
                    lstMessages.SelectedIndex = lstMessages.Items.Count - 1;

                    txtMessage.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Mesaj gönderilemedi: " + ex.Message);
                    Console.WriteLine("Gönderme hatası: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Bağlantı yok veya mesaj boş!");
            }
        }

        private void ChatForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            receiveThread?.Abort();
            tcpClient?.Close();
        }
    }
}