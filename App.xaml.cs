using System.Windows;

namespace GarageCarManager;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var login = new LoginWindow();
        var result = login.ShowDialog();

        if (result == true)
        {
            var main = new MainWindow();
            main.Show();
        }
        else
        {
            Shutdown();
        }
    }
}