using System.ComponentModel;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Input;

namespace Laba14Send
{
    public class SenderViewModel : INotifyPropertyChanged
    {
        private readonly UdpClient udpClient;
        private string speed;
        public event PropertyChangedEventHandler PropertyChanged;
        public string Speed
        {
            get => speed;
            set
            {
                speed = value;
                PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(Speed)));
            }
        }
        public ICommand SendCommand { get; }
        public SenderViewModel()
        {
            udpClient = new UdpClient();

            SendCommand = new RelayCommand(SendSpeed);
        }
        private async void SendSpeed()
        {
            byte[] data = Encoding.UTF8.GetBytes(Speed);
            IPEndPoint point =  new IPEndPoint(IPAddress.Parse("192.168.2.48"),5555);
            await udpClient.SendAsync(data, point);
        }
    }
}