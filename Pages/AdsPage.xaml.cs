using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace _122_Rubleva_Ads.Pages
{
    public partial class AdsPage : Page
    {
        private List<Ads> allAds;

        public AdsPage()
        {
            InitializeComponent();

            // Если есть авторизованный пользователь, показываем кнопку
            if (Application.Current.Properties["CurrentUser"] != null)
            {
                MyAdsButton.Visibility = Visibility.Visible;
            }

            LoadFilters();
            LoadAds();
        }

        private void LoadAds()
        {
            allAds = Entities.GetContext().Ads
                .Include("Categories")
                .Include("Cities")
                .Include("AdTypes")
                .Include("AdStatus")
                .Where(a => a.AdStatus != null && a.AdStatus.StatusName == "Активно")
                .ToList();

            foreach (var ad in allAds)
            {
                if (ad.Categories == null) ad.Categories = new Categories { CategoryName = "Нет категории" };
                if (ad.Cities == null) ad.Cities = new Cities { CityName = "Нет города" };
                if (ad.AdTypes == null) ad.AdTypes = new AdTypes { TypeName = "Нет типа" };
            }

            ApplyFilters();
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
        }

        private void ApplyFilters()
        {
            if (allAds == null || AdsList == null) return;

            IEnumerable<Ads> filtered = allAds;

            string query = SearchBox.Text?.Trim().ToLower();
            if (!string.IsNullOrWhiteSpace(query))
            {
                filtered = filtered.Where(a =>
                    (a.Title != null && a.Title.ToLower().Contains(query)) ||
                    (a.Description != null && a.Description.ToLower().Contains(query)) ||
                    (a.Categories?.CategoryName != null && a.Categories.CategoryName.ToLower().Contains(query)) ||
                    (a.Cities?.CityName != null && a.Cities.CityName.ToLower().Contains(query)) ||
                    (a.AdTypes?.TypeName != null && a.AdTypes.TypeName.ToLower().Contains(query))
                );
            }

            if (CategoryFilter.SelectedItem is Categories category && category.CategoryID != 0)
                filtered = filtered.Where(a => a.CategoryID == category.CategoryID);

            if (CityFilter.SelectedItem is Cities city && city.CityID != 0)
                filtered = filtered.Where(a => a.CityID == city.CityID);

            if (TypeFilter.SelectedItem is AdTypes type && type.AdTypeID != 0)
                filtered = filtered.Where(a => a.AdTypeID == type.AdTypeID);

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

            AdsList.ItemsSource = filtered.ToList();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void FilterChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void ClearFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            SortCombo.SelectedIndex = 0;
            CategoryFilter.SelectedIndex = 0;
            CityFilter.SelectedIndex = 0;
            TypeFilter.SelectedIndex = 0;
            ApplyFilters();
        }

        private void AdCard_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is StackPanel stackPanel && stackPanel.DataContext is Ads ad)
            {
                MessageBox.Show($"Вы выбрали объявление: {ad.Title}", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void MyAdsButton_Click(object sender, RoutedEventArgs e)
        {
            // Переход на отдельную страницу MyAdsPage
            if (Application.Current.Properties["CurrentUser"] is Users currentUser)
            {
                NavigationService.Navigate(new MyAdsPage(currentUser));
            }
        }
    }
}
