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
        /// Логика взаимодействия для OrderDetailsPage.xaml
        /// </summary>
        public partial class OrderDetailsPage : Page
        {
                private readonly int _orderId;
                private readonly string _imagesPath = @"C:\4 КУРС\модули\ProductsStore\Images";

                public OrderDetailsPage(int orderId)
                {
                        InitializeComponent();
                        _orderId = orderId;
                }

                private void Page_Loaded(object sender, RoutedEventArgs e)
                {
                        LoadOrderDetails();
                }

                private void LoadOrderDetails()
                {
                        try
                        {
                                using (var context = new Model.ProductsStoreEntities())
                                {
                                        var order = context.Orders
                                            .FirstOrDefault(o => o.OrdersId == _orderId && o.UserId == AuthManager.CurrentUserId);

                                        if (order == null)
                                        {
                                                MessageBox.Show("Заказ не найден или у вас нет доступа к этому заказу",
                                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                                NavigationService.GoBack();
                                                return;
                                        }

                                        tbOrderId.Text = order.OrdersId.ToString();
                                        tbOrderDate.Text = order.OrderDate.ToString("dd.MM.yyyy HH:mm");
                                        tbOrderTotal.Text = order.TotalAmount.ToString("N2") + " руб.";

                                        var status = context.Status.FirstOrDefault(s => s.OrderStatusId == order.Status);
                                        tbOrderStatus.Text = status?.Name ?? "Неизвестен";

                                        var orderItems = context.OrderItems
                                            .Where(oi => oi.OrderId == _orderId)
                                            .ToList();

                                        var orderItemViewModels = new List<OrderItemViewModel>();
                                        foreach (var item in orderItems)
                                        {
                                                var product = context.Products.FirstOrDefault(p => p.ProductsId == item.ProductId);
                                                if (product != null)
                                                {
                                                        BitmapImage image = LoadProductImage(product.ImageUrl);

                                                        orderItemViewModels.Add(new OrderItemViewModel
                                                        {
                                                                ProductName = product.Name,
                                                                Quantity = item.Quantity,
                                                                PriceAtOrder = item.PriceAtOrder,
                                                                TotalPrice = item.Quantity * item.PriceAtOrder,
                                                                Image = image
                                                        });
                                                }
                                                else
                                                {
                                                        orderItemViewModels.Add(new OrderItemViewModel
                                                        {
                                                                ProductName = "Неизвестный товар (ID: " + item.ProductId + ")",
                                                                Quantity = item.Quantity,
                                                                PriceAtOrder = item.PriceAtOrder,
                                                                TotalPrice = item.Quantity * item.PriceAtOrder,
                                                                Image = null
                                                        });
                                                }
                                        }

                                        ListViewOrderItems.ItemsSource = orderItemViewModels;
                                }
                        }
                        catch (Exception ex)
                        {
                                MessageBox.Show($"Ошибка загрузки деталей заказа: {ex.Message}",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                }

                private BitmapImage LoadProductImage(string imageFileName)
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

                private void BackToOrders_Click(object sender, RoutedEventArgs e)
                {
                        NavigationService.Navigate(new OrdersPage());
                }

                private class OrderItemViewModel
                {
                        public string ProductName { get; set; }
                        public int Quantity { get; set; }
                        public decimal PriceAtOrder { get; set; }
                        public decimal TotalPrice { get; set; }
                        public BitmapImage Image { get; set; }
                }
        }
}