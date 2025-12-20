using System;
using System.Windows;
using System.Windows.Navigation;
using System.Windows.Threading;

namespace _122_Rubleva_Ads
{
    public partial class MainWindow : Window
    {
        public static MainWindow Instance;

        private bool isLogged = false;
        private string currentUser = "Гость";

        public MainWindow()
        {
            InitializeComponent();
            Instance = this;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            // стартовая страница
            MainFrame.Navigate(new Pages.AdsPage());
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
                MainFrame.GoBack();
            else
                MessageBox.Show("Назад перейти нельзя.");
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (!isLogged)
            {
                MainFrame.Navigate(new Pages.AuthPage());
            }
            else
            {
                isLogged = false;
                currentUser = "Гость";
                UserNameLabel.Text = "Гость";
                LoginButton.Content = "Войти";

                // после выхода отправляем на авторизацию
                MainFrame.Navigate(new Pages.AuthPage());
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите закрыть окно?", "Выход",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }

        // обновление заголовка при переходах
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (e.Content is Pages.AuthPage)
                PageTitle.Text = "Авторизация";

            else if (e.Content is Pages.AdsPage)
                PageTitle.Text = "Объявления";
            else if (e.Content is Pages.MyAdsPage)
                PageTitle.Text = "Мои объявления";

            else if (e.Content is Pages.AddEditAdPage)
                PageTitle.Text = "Карточка объявления";

            //else
            //    PageTitle.Text = "Страница";
        }

        // Установка имени после логина
        public void SetUser(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                currentUser = "Гость";
                isLogged = false;
                LoginButton.Content = "Войти";
            }
            else
            {
                currentUser = fullName;
                isLogged = true;
                LoginButton.Content = "Выйти";
            }

            UserNameLabel.Text = currentUser;
        }
    }
}
