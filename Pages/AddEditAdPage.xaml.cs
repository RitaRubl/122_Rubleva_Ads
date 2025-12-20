using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualBasic;

namespace _122_Rubleva_Ads.Pages
{
    public partial class AddEditAdPage : Page
    {
        private Ads currentAd;
        private bool isNew;

        // Событие для уведомления MyAdsPage о сохранении
        public event Action AdSaved;

        public AddEditAdPage(Ads ad, bool isNew = false)
        {
            InitializeComponent();
            currentAd = ad;
            this.isNew = isNew;

            LoadCombos();
            LoadAdValues();
        }

        private void LoadCombos()
        {
            var db = Entities.GetContext();

            CategoryCombo.ItemsSource = db.Categories.ToList();
            CityCombo.ItemsSource = db.Cities.ToList();
            TypeCombo.ItemsSource = db.AdTypes.ToList();
            StatusCombo.ItemsSource = db.AdStatus.ToList();
        }

        private void LoadAdValues()
        {
            TitleTextBox.Text = currentAd.Title ?? "";
            DescriptionTextBox.Text = currentAd.Description ?? "";
            PriceTextBox.Text = currentAd.Price.ToString();

            CategoryCombo.SelectedValue = currentAd.CategoryID;
            CityCombo.SelectedValue = currentAd.CityID;
            TypeCombo.SelectedValue = currentAd.AdTypeID;
            StatusCombo.SelectedValue = currentAd.StatusID;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var db = Entities.GetContext(); // используем единый контекст

                Ads ad;
                if (isNew)
                {
                    ad = new Ads
                    {
                        UserID = currentAd.UserID,
                        PostDate = DateTime.Now
                    };
                    db.Ads.Add(ad);
                }
                else
                {
                    ad = db.Ads.First(a => a.AdID == currentAd.AdID);
                }

                // Присвоение значений
                ad.Title = TitleTextBox.Text;
                ad.Description = DescriptionTextBox.Text;
                ad.Price = int.TryParse(PriceTextBox.Text, out var price) ? price : 0;

                ad.CategoryID = (CategoryCombo.SelectedValue as int?) ?? 0;
                ad.CityID = (CityCombo.SelectedValue as int?) ?? 0;
                ad.AdTypeID = (TypeCombo.SelectedValue as int?) ?? 0;
                ad.StatusID = (StatusCombo.SelectedValue as int?) ?? 0;

                db.SaveChanges();

                // Сообщаем MyAdsPage, что объявление сохранено
                AdSaved?.Invoke();

                MessageBox.Show("Объявление сохранено.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
