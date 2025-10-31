using System;
using System.Threading;
using System.Windows.Forms;

namespace ChatUyg
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Sunucuyu başlat
            StartServer();

            // Client formunu başlat
            Application.Run(new ChatForm());
        }

        static void StartServer()
        {
            // Sunucuyu background thread'de başlat
            Thread serverThread = new Thread(() =>
            {
                ChatServer server = new ChatServer();
            });
            serverThread.IsBackground = true;
            serverThread.Start();

            // Sunucunun başlaması için kısa bekleme
            Thread.Sleep(1000);
        }
    }
}