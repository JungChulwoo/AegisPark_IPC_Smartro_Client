using System.Diagnostics;
using System.IO.Pipes;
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

namespace SMTWpfTest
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

        private async void click_payment(object sender, RoutedEventArgs e)
        {
            NamedPipeServerStream? pipeServer = null;
            NamedPipeClientStream? pipeClient = null;

            try
            {
                using (pipeServer = new NamedPipeServerStream("PAYMENT_REQ", PipeDirection.Out))
                {
                    await pipeServer.WaitForConnectionAsync();

                    string retString = "PAMENT|2000";
                    byte[] returnData = Encoding.UTF8.GetBytes(retString);

                    await pipeServer.WriteAsync(returnData, 0, returnData.Length);

                    await Task.Delay(200);

                    using (pipeClient = new NamedPipeClientStream(".", "PAYMENT_RET", PipeDirection.In))
                    {
                        await pipeClient.ConnectAsync();

                        byte[] buff = new byte[1024];

                        int len = await pipeClient.ReadAsync(buff, 0, buff.Length);
                        string message = Encoding.UTF8.GetString(buff, 0, len);
                        Debug.WriteLine("Received message: " + message);
                        massageBox.Text = message;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error: " + ex.Message);
                if (pipeServer != null)
                {
                    if (pipeServer.IsConnected)
                    {
                        pipeServer.Disconnect();
                    }
                    pipeServer.Dispose(); // 오류 발생 시 스트림 정리
                }
            }
            
        }

        private async void click_checkcardin(object sender, RoutedEventArgs e)
        {
            NamedPipeServerStream? pipeServer = null;
            NamedPipeClientStream? pipeClient = null;

            try
            {
                using (pipeServer = new NamedPipeServerStream("CHECK_CARDIN_REQ", PipeDirection.Out))
                {
                    await pipeServer.WaitForConnectionAsync();

                    string retString = "CheckCardIn";
                    byte[] returnData = Encoding.UTF8.GetBytes(retString);

                    await pipeServer.WriteAsync(returnData, 0, returnData.Length);

                    await Task.Delay(200);

                    using (pipeClient = new NamedPipeClientStream(".", "CHECK_CARDIN_RET", PipeDirection.In))
                    {
                        await pipeClient.ConnectAsync();

                        byte[] buff = new byte[1024];

                        int len = await pipeClient.ReadAsync(buff, 0, buff.Length);
                        string message = Encoding.UTF8.GetString(buff, 0, len);
                        Debug.WriteLine("Received message: " + message);
                        massageBox.Text = message;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error: " + ex.Message);
                if (pipeServer != null)
                {
                    if (pipeServer.IsConnected)
                    {
                        pipeServer.Disconnect();
                    }
                    pipeServer.Dispose(); // 오류 발생 시 스트림 정리
                }
            }
        }

        private void click_closeOther(object sender, RoutedEventArgs e)
        {
            Process[] processList = Process.GetProcessesByName("SMTWpfApp");
            for (int i = processList.Length - 1; i >= 0; i--)
            {
                processList[i].Kill();
                processList[i].Close();
            }
        }
    }
}