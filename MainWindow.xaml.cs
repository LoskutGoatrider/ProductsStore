using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using ProductsStore.Pages;

namespace ProductsStore
{
        public partial class MainWindow : Window
        {
                public MainWindow()
                {
                        InitializeComponent();

                        if (Services.AuthManager.IsAuthenticated)
                        {
                                // Загружаем корзину пользователя из БД
                                Services.CartManager.LoadCartFromDatabase();
                                MainFrame.Navigate(new ShopPage());
                                UpdateAuthStatus();
                        }
                        else
                        {
                                MainFrame.Navigate(new ShopPage());
                        }
                }

                public void UpdateAuthStatus()
                {
                        if (Services.AuthManager.IsAuthenticated)
                        {
                                AuthorizedPanel.Visibility = Visibility.Visible;
                                UnauthorizedPanel.Visibility = Visibility.Collapsed;
                                tbUserName.Text = Services.AuthManager.CurrentUserName;
                        }
                        else
                        {
                                AuthorizedPanel.Visibility = Visibility.Collapsed;
                                UnauthorizedPanel.Visibility = Visibility.Visible;
                        }
                }

                private void BtnShop_Click(object sender, RoutedEventArgs e)
                {
                        MainFrame.Navigate(new ShopPage());
                }

                private void BtnCart_Click(object sender, RoutedEventArgs e)
                {
                        MainFrame.Navigate(new CartPage());
                }

                private void BtnOrders_Click(object sender, RoutedEventArgs e)
                {
                        if (Services.AuthManager.IsAuthenticated)
                        {
                                MainFrame.Navigate(new OrdersPage());
                        }
                        else
                        {
                                MessageBox.Show("Для просмотра заказов необходимо авторизоваться",
                                    "Требуется авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
                                MainFrame.Navigate(new Authorization());
                        }
                }

                private void BtnLogin_Click(object sender, RoutedEventArgs e)
                {
                        MainFrame.Navigate(new Authorization());
                }

                private void BtnRegister_Click(object sender, RoutedEventArgs e)
                {
                        MainFrame.Navigate(new Registration());
                }

                private void BtnLogout_Click(object sender, RoutedEventArgs e)
                {
                        if (MessageBox.Show("Вы уверены, что хотите выйти?", "Выход",
                            MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                        {
                                Services.AuthManager.Logout();
                                // Очищаем корзину при выходе (опционально)
                                Services.CartManager.ClearCart();
                                UpdateAuthStatus();
                                MainFrame.Navigate(new ShopPage());
                        }
                }
        }
}