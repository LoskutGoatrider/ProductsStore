using ProductsStore.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace ProductsStore.Pages
{
        /// <summary>
        /// Логика взаимодействия для ShopPage.xaml
        /// </summary>
        public partial class ShopPage : Page
        {
                private readonly string _imagesPath = @"C:\4 КУРС\модули\ProductsStore\Images";
                private List<Model.Products> _allProducts;

                // Класс для элементов сортировки
                private class SortOption
                {
                        public string Tag { get; set; }
                        public string DisplayName { get; set; }
                }

                // Класс для элементов категорий
                private class CategoryItem
                {
                        public int CategoryId { get; set; }
                        public string Name { get; set; }
                }

                public ShopPage()
                {
                        InitializeComponent();
                        Loaded += Page_Loaded;

                        // Инициализация комбобоксов при загрузке
                        cmbCategory.Loaded += (s, e) =>
                        {
                                cmbCategory.Height = 35;
                                cmbCategory.VerticalContentAlignment = VerticalAlignment.Center;
                                cmbCategory.MaxDropDownHeight = 200;
                        };

                        cmbSort.Loaded += (s, e) =>
                        {
                                cmbSort.Height = 35;
                                cmbSort.VerticalContentAlignment = VerticalAlignment.Center;
                                cmbSort.MaxDropDownHeight = 200;
                        };
                }

                private void Page_Loaded(object sender, RoutedEventArgs e)
                {
                        LoadCategories();
                        LoadProducts();
                }

                private void LoadCategories()
                {
                        try
                        {
                                using (var context = new Model.ProductsStoreEntities())
                                {
                                        // Получаем все категории
                                        var categories = context.Category.ToList();

                                        // Создаем список для комбобокса
                                        var categoryList = new List<CategoryItem>
                    {
                        new CategoryItem { CategoryId = 0, Name = "Все категории" }
                    };

                                        // Добавляем реальные категории
                                        foreach (var category in categories)
                                        {
                                                categoryList.Add(new CategoryItem
                                                {
                                                        CategoryId = category.CategoryId,
                                                        Name = category.Name
                                                });
                                        }

                                        cmbCategory.ItemsSource = categoryList;
                                        cmbCategory.SelectedIndex = 0;
                                }
                        }
                        catch (Exception ex)
                        {
                                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                }

                private void LoadProducts()
                {
                        try
                        {
                                using (var context = new Model.ProductsStoreEntities())
                                {
                                        _allProducts = context.Products.ToList();

                                        // Загружаем опции сортировки
                                        var sortOptions = new List<SortOption>
                    {
                        new SortOption { Tag = "default", DisplayName = "По умолчанию" },
                        new SortOption { Tag = "name_asc", DisplayName = "По названию (А-Я)" },
                        new SortOption { Tag = "name_desc", DisplayName = "По названию (Я-А)" },
                        new SortOption { Tag = "price_asc", DisplayName = "По цене (возрастание)" },
                        new SortOption { Tag = "price_desc", DisplayName = "По цене (убывание)" }
                    };

                                        cmbSort.ItemsSource = sortOptions;
                                        cmbSort.SelectedIndex = 0;

                                        // Устанавливаем высоту выпадающего списка
                                        cmbSort.MaxDropDownHeight = 200;
                                        cmbCategory.MaxDropDownHeight = 200;

                                        ApplyFilters();
                                }
                        }
                        catch (Exception ex)
                        {
                                MessageBox.Show($"Ошибка загрузки продуктов: {ex.Message}",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                }

                private void ApplyFilters()
                {
                        try
                        {
                                if (_allProducts == null) return;

                                var filteredProducts = _allProducts;

                                // Применяем фильтрацию по категории
                                if (cmbCategory.SelectedItem is CategoryItem selectedCategory)
                                {
                                        int categoryId = selectedCategory.CategoryId;
                                        if (categoryId > 0)
                                        {
                                                filteredProducts = filteredProducts
                                                    .Where(p => p.CategoryId == categoryId)
                                                    .ToList();
                                        }
                                }

                                // Применяем сортировку
                                if (cmbSort.SelectedItem is SortOption selectedSort)
                                {
                                        string sortTag = selectedSort.Tag;

                                        // Классический switch вместо switch expression
                                        switch (sortTag)
                                        {
                                                case "name_asc":
                                                        filteredProducts = filteredProducts.OrderBy(p => p.Name).ToList();
                                                        break;
                                                case "name_desc":
                                                        filteredProducts = filteredProducts.OrderByDescending(p => p.Name).ToList();
                                                        break;
                                                case "price_asc":
                                                        filteredProducts = filteredProducts.OrderBy(p => p.Price).ToList();
                                                        break;
                                                case "price_desc":
                                                        filteredProducts = filteredProducts.OrderByDescending(p => p.Price).ToList();
                                                        break;
                                                default:
                                                        // По умолчанию - без сортировки
                                                        break;
                                        }
                                }

                                // Преобразуем для отображения
                                var productList = filteredProducts.Select(product => new
                                {
                                        product.ProductsId,
                                        product.Name,
                                        product.Price,
                                        ImagePath = LoadImage(product.ImageUrl)
                                }).ToList();

                                ListViewProducts.ItemsSource = productList;
                        }
                        catch (Exception ex)
                        {
                                MessageBox.Show($"Ошибка применения фильтров: {ex.Message}",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                }

                private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
                {
                        ApplyFilters();
                }

                private void CmbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
                {
                        ApplyFilters();
                }

                private void BtnResetFilters_Click(object sender, RoutedEventArgs e)
                {
                        // Сбрасываем фильтры
                        cmbCategory.SelectedIndex = 0;
                        cmbSort.SelectedIndex = 0;

                        // Применяем фильтры (покажем все продукты)
                        ApplyFilters();

                        MessageBox.Show("Фильтры сброшены", "Информация",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                }

                private BitmapImage LoadImage(string imageFileName)
                {
                        if (string.IsNullOrEmpty(imageFileName))
                                return null;

                        try
                        {
                                string fullPath = Path.Combine(_imagesPath, imageFileName);

                                if (!File.Exists(fullPath))
                                {
                                        string fileNameWithoutExt = Path.GetFileNameWithoutExtension(imageFileName);
                                        string[] extensionsToTry = { ".png", ".jpg", ".jpeg", ".gif", ".bmp" };

                                        foreach (var ext in extensionsToTry)
                                        {
                                                string alternativePath = Path.Combine(_imagesPath, fileNameWithoutExt + ext);
                                                if (File.Exists(alternativePath))
                                                {
                                                        fullPath = alternativePath;
                                                        break;
                                                }
                                        }

                                        if (!File.Exists(fullPath))
                                                return null;
                                }

                                return LoadBitmapImage(fullPath);
                        }
                        catch
                        {
                                return null;
                        }
                }

                private BitmapImage LoadBitmapImage(string path)
                {
                        try
                        {
                                var bitmap = new BitmapImage();
                                bitmap.BeginInit();
                                bitmap.UriSource = new Uri(path, UriKind.Absolute);
                                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                                bitmap.EndInit();
                                bitmap.Freeze();
                                return bitmap;
                        }
                        catch
                        {
                                return null;
                        }
                }

                private void AddToCart_Click(object sender, RoutedEventArgs e)
                {
                        if (sender is Button button && button.Tag is int productId)
                        {
                                try
                                {
                                        using (var context = new Model.ProductsStoreEntities())
                                        {
                                                var product = context.Products.FirstOrDefault(p => p.ProductsId == productId);

                                                if (product != null)
                                                {
                                                        string productName = product.Name;
                                                        decimal price = product.Price;

                                                        BitmapImage image = LoadImage(product.ImageUrl);

                                                        CartManager.AddToCart(productId, productName, price, image);

                                                        MessageBox.Show($"Товар '{productName}' добавлен в корзину!",
                                                            "Корзина", MessageBoxButton.OK, MessageBoxImage.Information);
                                                }
                                        }
                                }
                                catch (Exception ex)
                                {
                                        MessageBox.Show($"Ошибка добавления в корзину: {ex.Message}",
                                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                        }
                }
        }
}