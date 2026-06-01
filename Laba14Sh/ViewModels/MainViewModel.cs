using Laba14Sh;
using System.ComponentModel;
using System.Net.Sockets;
using System.Text;
using System.Windows.Input;
using System.Windows.Threading;

namespace Laba14Sh
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private DispatcherTimer timer;
        private UdpClient udpServer;
        private double speed = 1.41;
        private bool firstFinished = false;
        private double bubble1Y = 180;
        private double bubble2Y = 180;
        public event PropertyChangedEventHandler PropertyChanged;
        public double Bubble1Y
        {
            get => bubble1Y;
            set
            {
                bubble1Y = value;
                PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(Bubble1Y)));
            }
        }
        public double Bubble2Y
        {
            get => bubble2Y;
            set
            {
                bubble2Y = value;
                PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(Bubble2Y)));
            }
        }
        public ICommand StartCommand { get; }
        public ICommand StopCommand { get; }
        public MainViewModel()
        {
            StartCommand = new RelayCommand(Start);
            StopCommand = new RelayCommand(Stop);
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(100);
            timer.Tick += Timer_Tick;
            udpServer = new UdpClient(5555);
            ReceiveMessage();
        }
        private void Start()
        {
            timer.Start();
        }
        private void Stop()
        {
            timer.Stop();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (!firstFinished)
            {
                Bubble1Y -= speed;
                if (Bubble1Y <= 0)
                {
                    Bubble1Y = 0;
                    firstFinished = true;
                }
            }
            else
            {
                Bubble2Y -= speed;
                if (Bubble2Y <= 0)
                {
                    Bubble2Y = 0;
                    timer.Stop();
                }
            }
        }
        private async void ReceiveMessage()
        {
            while (true)
            {
                var result = await udpServer.ReceiveAsync();
                string message = Encoding.UTF8.GetString(result.Buffer);
                speed = double.Parse(message);
            }
        }
    }
}