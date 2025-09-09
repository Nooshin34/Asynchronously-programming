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

namespace Asynchronous_programming
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();



        }

        private void Synch_Click(object sender, RoutedEventArgs e)
        {
            /*when we click first button this function called and lines execute one by one 
             and for 10 seconds our application locked to first line (sleep()) complete successfully*/
            Sleep();
            textBlock.Text = "Done synchronously!";
        }

        private async void Asynch_Click(object sender, RoutedEventArgs e)
        {
            /*when we click second button this function called and lines execute one by one 
             but because of async/await our program doesn't lock and go to next line but finally 
            wait for first line (await Sleep2())*/
            await Sleep2();
            textBlock.Text = "Done Asynchronusly!";
        }

        void Sleep()
        {
            Thread.Sleep(10000);
        }

        private async Task Sleep2()
        {
            await Task.Delay(10000); 
        }
    }
}