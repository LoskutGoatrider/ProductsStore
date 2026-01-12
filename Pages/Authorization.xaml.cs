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
using ProductsStore.Pages;

namespace ProductsStore.Pages
{
        /// <summary>
        /// Логика взаимодействия для Authorization.xaml
        /// </summary>
        public partial class Authorization : Page
        {
                public Authorization()
                {
                        InitializeComponent();
                }

                private void BtnLogin_Click(object sender, RoutedEventArgs e)
                {
                        var errors = "";

                        if (string.IsNullOrWhiteSpace(tbUsernameEmail.Text))
                                errors += "• Введите логин или email\n";

                        if (string.IsNullOrWhiteSpace(pbPassword.Password))
                                errors += "• Введите пароль\n";

                        if (!string.IsNullOrEmpty(errors))
                        {
                                MessageBox.Show(errors.Trim(), "Ошибка валидации",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                                return;
                        }

                        try
                        {
                                string passwordHash = Services.Hash.HashPassword(pbPassword.Password);

                                using (var context = new Model.ProductsStoreEntities())
                                {
                                        var user = context.Users.FirstOrDefault(u =>
                                            (u.Username == tbUsernameEmail.Text || u.Email == tbUsernameEmail.Text) &&
                                            u.PasswordHash == passwordHash);

                                        if (user != null)
                                        {
                                                Services.AuthManager.Login(user.UsersId, user.Username);

                                                NavigationService.Navigate(new ShopPage());

                                                var mainWindow = Application.Current.MainWindow as MainWindow;
                                                if (mainWindow != null)
                                                {
                                                        mainWindow.UpdateAuthStatus();
                                                }
                                        }
                                        else
                                        {
                                                MessageBox.Show("• Неверный логин/email или пароль",
                                                    "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                                        }
                                }
                        }
                        catch (Exception ex)
                        {
                                MessageBox.Show($"• Ошибка входа: {ex.Message}",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                }

                private void BtnToRegister_Click(object sender, RoutedEventArgs e)
                {
                        NavigationService.Navigate(new Registration());
                }
        }
}