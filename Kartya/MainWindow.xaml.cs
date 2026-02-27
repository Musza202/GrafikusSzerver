using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Net;
using System.Net.Sockets;
using System.Linq;

namespace Kartya
{
    
    public partial class MainWindow : Window
    {
        TcpListener server;
        List<TcpClient> clients = new List<TcpClient>();

        async void StartServer()
        {
            server = new TcpListener(IPAddress.Any, 5000);
            server.Start();

            while (true)
            {
                var client = await server.AcceptTcpClientAsync();
                clients.Add(client);
                HandleClient(client);
            }
        }
        async void HandleClient(TcpClient client)
        {
            var stream = client.GetStream();
            byte[] buffer = new byte[1024];

            try
            {
                while (true)
                {
                    int byteCount = await stream.ReadAsync(buffer, 0, buffer.Length);

                    if (byteCount == 0)
                        break;

                    string message = Encoding.UTF8.GetString(buffer, 0, byteCount);
                    Broadcast(message);
                }
            }
            catch
            {
                // kapcsolat hiba
            }
            finally
            {
                clients.Remove(client);
                client.Close();
            }
        }
        async void Broadcast(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);

            foreach (var client in clients.ToList()) 
            {
                try
                {
                    var stream = client.GetStream();
                    await stream.WriteAsync(data, 0, data.Length);
                }
                catch
                {
                    clients.Remove(client);
                }
            }

            Dispatcher.Invoke(() =>
            {
                chat.AppendText(message + Environment.NewLine);
                chat.ScrollToEnd();
            });
        }
        private void kuldes_Click(object sender, RoutedEventArgs e)
        {
            string message = "SERVER: " + bemenet.Text;
            Broadcast(message);
            bemenet.Clear();
        }

        public MainWindow()
        {
            InitializeComponent();
            _ = Task.Run(() => StartServer());
        }

    }
}