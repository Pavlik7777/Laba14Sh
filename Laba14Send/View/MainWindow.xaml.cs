using System.Windows;

namespace Laba14Send
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new SenderViewModel();
        }
    }
}