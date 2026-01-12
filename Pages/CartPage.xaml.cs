using ProductsStore.Model;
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
        /// Логика взаимодействия для CartPage.xaml
        /// </summary>
        public partial class CartPage : Page
        {
                public CartPage()
                {
                        InitializeComponent();
                }

                private void Page_Loaded(object sender, RoutedEventArgs e)
                {
                        LoadCart();
                }

                private void LoadCart()
                {
                        try
                        {
                                if (AuthManager.IsAuthenticated)
                                {
                                        CartManager.LoadCartFromDatabase();
                                }

                                ListViewCart.ItemsSource = CartManager.CartItems;

                                UpdateHeaderInfo();
                                UpdateCheckoutButtonState();
                                UpdateEmptyCartMessage();
                        }
                        catch (Exception ex)
                        {
                                MessageBox.Show($"Ошибка загрузки корзины: {ex.Message}",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                }

                private void UpdateHeaderInfo()
                {
                        int uniqueProducts = CartManager.GetUniqueProductsCount();
                        decimal totalPrice = CartManager.GetTotalPrice();

                        tbUniqueProducts.Text = uniqueProducts.ToString();
                        tbTotalPrice.Text = $"{totalPrice:N2} руб.";
                }

                private void UpdateCheckoutButtonState()
                {
                        btnCheckout.IsEnabled = AuthManager.IsAuthenticated && CartManager.CartItems.Count > 0;

                        if (!AuthManager.IsAuthenticated)
                        {
                                btnCheckout.ToolTip = "Для оформления заказа необходимо авторизоваться";
                        }
                        else if (CartManager.CartItems.Count == 0)
                        {
                                btnCheckout.ToolTip = "Корзина пуста";
                        }
                        else
                        {
                                btnCheckout.ToolTip = $"Оформить заказ на сумму {CartManager.GetTotalPrice():N2} руб.";
                        }
                }

                private void UpdateEmptyCartMessage()
                {
                        tbEmptyCart.Visibility = CartManager.CartItems.Count == 0
                            ? Visibility.Visible
                            : Visibility.Collapsed;
                }

                private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
                {
                        if (sender is Button button && button.Tag is int productId)
                        {
                                var cartItem = CartManager.CartItems.FirstOrDefault(item => item.ProductId == productId);
                                if (cartItem != null)
                                {
                                        CartManager.UpdateQuantity(productId, cartItem.Quantity + 1);
                                        RefreshCart();
                                }
                        }
                }

                private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
                {
                        if (sender is Button button && button.Tag is int productId)
                        {
                                var cartItem = CartManager.CartItems.FirstOrDefault(item => item.ProductId == productId);
                                if (cartItem != null)
                                {
                                        if (cartItem.Quantity > 1)
                                        {
                                                CartManager.UpdateQuantity(productId, cartItem.Quantity - 1);
                                        }
                                        else
                                        {
                                                CartManager.RemoveFromCart(productId);
                                        }
                                        RefreshCart();
                                }
                        }
                }

                private void RemoveFromCart_Click(object sender, RoutedEventArgs e)
                {
                        if (sender is Button button && button.Tag is int productId)
                        {
                                var cartItem = CartManager.CartItems.FirstOrDefault(item => item.ProductId == productId);
                                if (cartItem != null)
                                {
                                        if (MessageBox.Show($"Удалить '{cartItem.ProductName}' из корзины?",
                                            "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                                        {
                                                CartManager.RemoveFromCart(productId);
                                                RefreshCart();
                                        }
                                }
                        }
                }

                private void ClearCart_Click(object sender, RoutedEventArgs e)
                {
                        if (CartManager.CartItems.Count > 0)
                        {
                                if (MessageBox.Show("Очистить всю корзину?",
                                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                                {
                                        CartManager.ClearCart();
                                        RefreshCart();
                                }
                        }
                }

                private void Checkout_Click(object sender, RoutedEventArgs e)
                {
                        if (!AuthManager.IsAuthenticated)
                        {
                                MessageBox.Show("Для оформления заказа необходимо авторизоваться",
                                    "Требуется авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
                                NavigationService.Navigate(new Authorization());
                                return;
                        }

                        if (CartManager.CartItems.Count == 0)
                        {
                                MessageBox.Show("Корзина пуста. Добавьте товары для оформления заказа.",
                                    "Корзина пуста", MessageBoxButton.OK, MessageBoxImage.Warning);
                                return;
                        }

                        if (MessageBox.Show($"Оформить заказ на сумму {CartManager.GetTotalPrice():N2} руб.?",
                            "Подтверждение заказа", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                        {
                                try
                                {
                                        CreateOrder();
                                }
                                catch (Exception ex)
                                {
                                        MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}",
                                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                        }
                }

                private void CreateOrder()
                {
                        using (var context = new Model.ProductsStoreEntities())
                        {
                                var order = new Model.Orders
                                {
                                        UserId = AuthManager.CurrentUserId,
                                        OrderDate = DateTime.Now,
                                        TotalAmount = CartManager.GetTotalPrice(),
                                        Status = 1 
                                };

                                context.Orders.Add(order);
                                context.SaveChanges(); 

                                foreach (var cartItem in CartManager.CartItems)
                                {
                                        var orderItem = new Model.OrderItems
                                        {
                                                OrderId = order.OrdersId,
                                                ProductId = cartItem.ProductId,
                                                Quantity = cartItem.Quantity,
                                                PriceAtOrder = cartItem.Price
                                        };

                                        context.OrderItems.Add(orderItem);
                                }

                                context.SaveChanges();

                                CartManager.ClearCart();

                                MessageBox.Show($"Заказ №{order.OrdersId} успешно оформлен!",
                                    "Заказ оформлен", MessageBoxButton.OK, MessageBoxImage.Information);

                                NavigationService.Navigate(new OrdersPage());
                        }
                }

                private void RefreshCart()
                {
                        ListViewCart.Items.Refresh();
                        UpdateHeaderInfo();
                        UpdateCheckoutButtonState();
                        UpdateEmptyCartMessage();
                }
        }
}