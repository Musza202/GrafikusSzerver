using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
namespace Kliens
{
    public partial class MainWindow : Window
    {
        TcpClient client;
        NetworkStream stream;

        public MainWindow()
        {
            InitializeComponent();
            ConnectToServer("10.210.71.252", 5000); // A szerver IP-je + port
        }

        async void ConnectToServer(string ip, int port)
        {
            try
            {
                client = new TcpClient();
                await client.ConnectAsync(ip, port);
                stream = client.GetStream();

                _ = Task.Run(() => ReceiveMessages()); // háttérben figyel
                chat.AppendText("Csatlakozva a szerverhez!" + Environment.NewLine);
            }
            catch (Exception ex)
            {
                chat.AppendText("Hiba a csatlakozásnál: " + ex.Message + Environment.NewLine);
            }
        }

        async Task ReceiveMessages()
        {
            byte[] buffer = new byte[1024];

            try
            {
                while (true)
                {
                    int byteCount = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (byteCount == 0)
                        break;

                    string message = Encoding.UTF8.GetString(buffer, 0, byteCount);

                    if (message == "SERVER:  kék")
                    {
                        Dispatcher.Invoke(() =>
                        {
                            lampa.Fill = new SolidColorBrush(Colors.Blue);
                        });
                    }
                    else 
                    {
                        Dispatcher.Invoke(() =>
                        {
                            chat.AppendText(message + Environment.NewLine);
                            chat.ScrollToEnd();
                        });
                    }

                    
                }
            }
            catch
            {
                Dispatcher.Invoke(() =>
                    chat.AppendText("Kapcsolat megszakadt." + Environment.NewLine));
            }
        }

        private async void kuldes_Click(object sender, RoutedEventArgs e)
        {
            if (stream != null && !string.IsNullOrEmpty(bemenet.Text))
            {
                string message = "CLIENT: " + bemenet.Text;
                byte[] data = Encoding.UTF8.GetBytes(message);
                await stream.WriteAsync(data, 0, data.Length);
                bemenet.Clear();
            }
        }
    }
}