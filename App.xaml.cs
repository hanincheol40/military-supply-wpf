using System.IO;
using System.Windows;
using MilitarySupply.Services;

namespace MilitarySupply
{
    public partial class App : Application
    {
        internal static string DataPath { get; } = Path.Combine(AppContext.BaseDirectory, "Data", "data.json");
        private FileStream? dataLock;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                dataLock = SupplyService.TryAcquireDataLock(DataPath);
                if (dataLock == null)
                {
                    MessageBox.Show("같은 데이터를 사용하는 프로그램이 이미 실행 중입니다.", "중복 실행",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    Shutdown();
                    return;
                }

                var window = new MainWindow();
                MainWindow = window;
                window.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("프로그램을 시작할 수 없습니다.\n" + ex.Message, "시작 오류",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                base.OnExit(e);
            }
            finally
            {
                dataLock?.Dispose();
            }
        }
    }
}
