using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Client
{
    public partial class Form1 : Form
    {
        private Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string serverIp = txtIp.Text;

            if (string.IsNullOrEmpty(serverIp))
            {
                serverIp = "127.0.0.1";
            }

            int port = int.Parse(txtPort.Text);

            EndPoint serverEP = new IPEndPoint(IPAddress.Parse(serverIp), port);

            try
            {
                string msg = txtMessage.Text;
                byte[] data = Encoding.UTF8.GetBytes(msg);
                await socket.SendToAsync(data, serverEP);

                while (true)
                {
                    byte[] buffer = new byte[1024];
                    SocketReceiveFromResult received = await socket.ReceiveFromAsync(buffer, SocketFlags.None, serverEP);
                    serverEP = received.RemoteEndPoint;
                    string reply = Encoding.UTF8.GetString(buffer, 0, received.ReceivedBytes);

                    if (reply == "--ENDLOOP")
                    {
                        break;
                    }

                    txtAnswer.Text = reply;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
