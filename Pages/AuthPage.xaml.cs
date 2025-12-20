using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _122_Rubleva_Ads.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void ButtonEnter_OnClick(object sender, RoutedEventArgs e)
        {
            string login = TextBoxLogin.Text;
            string password = PasswordBox.Visibility == Visibility.Visible ? PasswordBox.Password : PasswordTextBox.Text;

            // Проверка на пустые поля
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                LoginErrorText.Visibility = string.IsNullOrEmpty(login) ? Visibility.Visible : Visibility.Hidden;
                PasswordErrorText.Visibility = string.IsNullOrEmpty(password) ? Visibility.Visible : Visibility.Hidden;
                return;
            }

            LoginErrorText.Visibility = Visibility.Hidden;
            PasswordErrorText.Visibility = Visibility.Hidden;

            using (var db = new Entities())
            {
                var user = db.Users.FirstOrDefault(u => u.UserLogin == login && u.UserPassword == password);

                if (user == null)
                {
                    MessageBox.Show("Пользователь с такими данными не найден!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Сохраняем текущего пользователя и его роль
                Application.Current.Properties["CurrentUser"] = user;

                // ⬅ Обновляем ФИО в главном окне
                MainWindow.Instance.SetUser($"{user.UserLogin}");

                // Показываем сообщение об успешном входе
                MessageBox.Show("Вход выполнен успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // Переходим на страницу товаров (если нужно)
                NavigationService?.Navigate(new Pages.AdsPage());
            }
        }




        private void TextBoxLogin_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoginErrorText.Visibility = Visibility.Hidden;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            PasswordErrorText.Visibility = Visibility.Hidden;
        }

        private void ShowPasswordCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            PasswordTextBox.Text = PasswordBox.Password;
            PasswordBox.Visibility = Visibility.Hidden;
            PasswordTextBox.Visibility = Visibility.Visible;
        }

        private void ShowPasswordCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            PasswordBox.Password = PasswordTextBox.Text;
            PasswordTextBox.Visibility = Visibility.Hidden;
            PasswordBox.Visibility = Visibility.Visible;
        }

        private void ButtonView_OnClick(object sender, RoutedEventArgs e)
        {
           //NavigationService?.Navigate(new Pages.ProductPage());
        }
    }
}
