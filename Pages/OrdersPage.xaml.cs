using ProductsStore.Services;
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

namespace ProductsStore.Pages
{
        /// <summary>
        /// Логика взаимодействия для OrdersPage.xaml
        /// </summary>
        public partial class OrdersPage : Page
        {
                public OrdersPage()
                {
                        InitializeComponent();
                }

                private void Page_Loaded(object sender, RoutedEventArgs e)
                {
                        if (!AuthManager.IsAuthenticated)
                        {
                                MessageBox.Show("Для просмотра заказов необходимо авторизоваться",
                                    "Требуется авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
                                NavigationService.GoBack();
                                return;
                        }

                        LoadOrders();
                }

                private void LoadOrders()
                {
                        try
                        {
                                using (var context = new Model.ProductsStoreEntities())
                                {
                                        var orders = context.Orders
                                            .Where(o => o.UserId == AuthManager.CurrentUserId)
                                            .OrderByDescending(o => o.OrderDate)
                                            .ToList();

                                        var orderViewModels = new List<OrderViewModel>();
                                        foreach (var order in orders)
                                        {
                                                var status = context.Status.FirstOrDefault(s => s.OrderStatusId == order.Status);

                                                orderViewModels.Add(new OrderViewModel
                                                {
                                                        OrdersId = order.OrdersId,
                                                        OrderDate = order.OrderDate,
                                                        TotalAmount = order.TotalAmount,
                                                        StatusName = status?.Name ?? "Неизвестен",
                                                        StatusColor = GetStatusColor(order.Status)
                                                });
                                        }

                                        ListViewOrders.ItemsSource = orderViewModels;

                                        tbNoOrders.Visibility = orderViewModels.Count == 0
                                            ? Visibility.Visible
                                            : Visibility.Collapsed;
                                }
                        }
                        catch (Exception ex)
                        {
                                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                }

                private SolidColorBrush GetStatusColor(int statusId)
                {
                        switch (statusId)
                        {
                                case 1:
                                        return new SolidColorBrush(Colors.Green);     
                                case 2:
                                        return new SolidColorBrush(Colors.Orange);     
                                case 3:
                                        return new SolidColorBrush(Colors.Blue);       
                                case 4:
                                        return new SolidColorBrush(Colors.Gray);      
                                case 5:
                                        return new SolidColorBrush(Colors.Red);       
                                default:
                                        return new SolidColorBrush(Colors.Black);
                        }
                }

                private void ViewOrderDetails_Click(object sender, RoutedEventArgs e)
                {
                        if (sender is Button button && button.Tag is int orderId)
                        {
                                NavigationService.Navigate(new OrderDetailsPage(orderId));
                        }
                }

                private class OrderViewModel
                {
                        public int OrdersId { get; set; }
                        public DateTime OrderDate { get; set; }
                        public decimal TotalAmount { get; set; }
                        public string StatusName { get; set; }
                        public SolidColorBrush StatusColor { get; set; }
                }
        }
}