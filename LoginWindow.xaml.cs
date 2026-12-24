using System.Windows;

namespace GarageCarManager;

public partial class LoginWindow : Window
{
    // Простая учётная запись для учебного проекта
    private const string ValidLogin = "admin";
    private const string ValidPassword = "admin";

    public LoginWindow()
    {
        InitializeComponent();
        Loaded += (s, e) => LoginBox.Focus();
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        if (LoginBox.Text.Trim() == ValidLogin && PasswordBox.Password == ValidPassword)
        {
            DialogResult = true;
            Close();
        }
        else
        {
            MessageBox.Show("Неверный логин или пароль", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            PasswordBox.Clear();
            LoginBox.Focus();
            LoginBox.SelectAll();
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}