using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace _122_Rubleva_Ads.Pages
{
    public partial class MyAdsPage : Page
    {
        private Users currentUser;
        private List<Ads> allAds;

        public MyAdsPage(Users user)
        {
            InitializeComponent();
            currentUser = user;
            LoadFilters();
            LoadMyAds();
        }

        private void LoadMyAds()
        {
            var db = Entities.GetContext();

            allAds = db.Ads
                .Include("Categories")
                .Include("Cities")
                .Include("AdTypes")
                .Include("AdStatus")
                .Where(a => a.UserID == currentUser.UserID)
                .ToList();

            foreach (var ad in allAds)
            {
                if (ad.Categories == null) ad.Categories = new Categories { CategoryName = "Нет категории" };
                if (ad.Cities == null) ad.Cities = new Cities { CityName = "Нет города" };
                if (ad.AdTypes == null) ad.AdTypes = new AdTypes { TypeName = "Нет типа" };
                if (ad.AdStatus == null) ad.AdStatus = new AdStatus { StatusName = "Нет статуса" };
            }

            ApplyFilters();
            UpdateProfit(); 
        }

        private void LoadFilters()
        {
            var db = Entities.GetContext();

            var categories = db.Categories.ToList();
            categories.Insert(0, new Categories { CategoryID = 0, CategoryName = "Все категории" });
            CategoryFilter.ItemsSource = categories;
            CategoryFilter.DisplayMemberPath = "CategoryName";
            CategoryFilter.SelectedIndex = 0;

            var cities = db.Cities.ToList();
            cities.Insert(0, new Cities { CityID = 0, CityName = "Все города" });
            CityFilter.ItemsSource = cities;
            CityFilter.DisplayMemberPath = "CityName";
            CityFilter.SelectedIndex = 0;

            var types = db.AdTypes.ToList();
            types.Insert(0, new AdTypes { AdTypeID = 0, TypeName = "Все типы" });
            TypeFilter.ItemsSource = types;
            TypeFilter.DisplayMemberPath = "TypeName";
            TypeFilter.SelectedIndex = 0;

            var statuses = db.AdStatus.ToList();
            statuses.Insert(0, new AdStatus { StatusID = 0, StatusName = "Все статусы" });
            StatusFilter.ItemsSource = statuses;
            StatusFilter.DisplayMemberPath = "StatusName";
            StatusFilter.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            if (allAds == null) return;

            IEnumerable<Ads> filtered = allAds;

            string query = SearchBox.Text?.Trim().ToLower();
            if (!string.IsNullOrEmpty(query))
            {
                filtered = filtered.Where(a =>
                    (a.Title?.ToLower().Contains(query) ?? false) ||
                    (a.Description?.ToLower().Contains(query) ?? false) ||
                    (a.Categories?.CategoryName?.ToLower().Contains(query) ?? false) ||
                    (a.Cities?.CityName?.ToLower().Contains(query) ?? false) ||
                    (a.AdTypes?.TypeName?.ToLower().Contains(query) ?? false) ||
                    (a.AdStatus?.StatusName?.ToLower().Contains(query) ?? false)
                );
            }

            if (CategoryFilter.SelectedItem is Categories cat && cat.CategoryID != 0)
                filtered = filtered.Where(a => a.CategoryID == cat.CategoryID);

            if (CityFilter.SelectedItem is Cities city && city.CityID != 0)
                filtered = filtered.Where(a => a.CityID == city.CityID);

            if (TypeFilter.SelectedItem is AdTypes type && type.AdTypeID != 0)
                filtered = filtered.Where(a => a.AdTypeID == type.AdTypeID);

            if (StatusFilter.SelectedItem is AdStatus status && status.StatusID != 0)
                filtered = filtered.Where(a => a.StatusID == status.StatusID);

            if (SortCombo.SelectedItem is ComboBoxItem sortItem)
            {
                switch (sortItem.Content?.ToString())
                {
                    case "Цена ↑": filtered = filtered.OrderBy(a => a.Price); break;
                    case "Цена ↓": filtered = filtered.OrderByDescending(a => a.Price); break;
                    case "Дата ↑": filtered = filtered.OrderBy(a => a.PostDate); break;
                    case "Дата ↓": filtered = filtered.OrderByDescending(a => a.PostDate); break;
                }
            }

            MyAdsList.ItemsSource = filtered.ToList();
        }

        private void UpdateProfit()
        {
            if (allAds == null) return;

            int profit = allAds
                .Where(a => a.StatusID == 2)
                .Sum(a => a.Price);

            ProfitTextBox.Text = profit.ToString("N0") + " ₽";
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void FilterChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void ClearFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            CategoryFilter.SelectedIndex = 0;
            CityFilter.SelectedIndex = 0;
            TypeFilter.SelectedIndex = 0;
            StatusFilter.SelectedIndex = 0;
            SortCombo.SelectedIndex = 0;
            ApplyFilters();
        }

        private void AddAdButton_Click(object sender, RoutedEventArgs e)
        {
            Ads newAd = new Ads { UserID = currentUser.UserID, PostDate = DateTime.Now };
            var addPage = new AddEditAdPage(newAd, isNew: true);

            addPage.AdSaved += () =>
            {
                LoadMyAds();
                UpdateProfit();
            };

            NavigationService.Navigate(addPage);
        }

        private void AdCard_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (MyAdsList.SelectedItem is Ads ad)
            {
                var editPage = new AddEditAdPage(ad);

                editPage.AdSaved += () =>
                {
                    LoadMyAds();
                    UpdateProfit();
                };

                NavigationService.Navigate(editPage);
            }
        }

        private void DeleteAdButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedAds = MyAdsList.SelectedItems.Cast<Ads>().ToList();
            if (selectedAds.Count == 0)
            {
                MessageBox.Show("Сначала выберите объявления для удаления.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show($"Вы действительно хотите удалить {selectedAds.Count} объявление(ий)?",
                "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                var db = Entities.GetContext();
                foreach (var ad in selectedAds)
                {
                    db.Ads.Remove(ad);
                }
                db.SaveChanges();
                LoadMyAds();
                UpdateProfit();
            }
        }
    }
}
