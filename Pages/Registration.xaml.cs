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
        /// Логика взаимодействия для Registration.xaml
        /// </summary>
        public partial class Registration : Page
        {
                public Registration()
                {
                        InitializeComponent();
                }

                private void BtnRegister_Click(object sender, RoutedEventArgs e)
                {
                        var errors = "";

                        if (string.IsNullOrWhiteSpace(tbUsername.Text))
                                errors += "• Введите имя пользователя\n";

                        if (string.IsNullOrWhiteSpace(tbEmail.Text))
                                errors += "• Введите email\n";

                        if (string.IsNullOrWhiteSpace(pbPassword.Password))
                                errors += "• Введите пароль\n";

                        if (string.IsNullOrWhiteSpace(pbPasswordConfirm.Password))
                                errors += "• Подтвердите пароль\n";

                        if (!string.IsNullOrWhiteSpace(tbEmail.Text) && !IsValidEmail(tbEmail.Text))
                                errors += "• Введите корректный email (формат: example@mail.com)\n";

                        if (!string.IsNullOrWhiteSpace(pbPassword.Password) && pbPassword.Password.Length < 6)
                                errors += "• Пароль должен содержать минимум 6 символов\n";

                        if (!string.IsNullOrWhiteSpace(pbPassword.Password) &&
                            !string.IsNullOrWhiteSpace(pbPasswordConfirm.Password) &&
                            pbPassword.Password != pbPasswordConfirm.Password)
                                errors += "• Пароли не совпадают\n";

                        if (!string.IsNullOrEmpty(errors))
                        {
                                MessageBox.Show(errors.Trim(), "Ошибка валидации",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                                return;
                        }

                        try
                        {
                                using (var context = new Model.ProductsStoreEntities())
                                {
                                        if (context.Users.Any(u => u.Username == tbUsername.Text))
                                        {
                                                MessageBox.Show("• Пользователь с таким именем уже существует",
                                                    "Ошибка регистрации", MessageBoxButton.OK, MessageBoxImage.Error);
                                                return;
                                        }

                                        if (context.Users.Any(u => u.Email == tbEmail.Text))
                                        {
                                                MessageBox.Show("• Пользователь с таким email уже существует",
                                                    "Ошибка регистрации", MessageBoxButton.OK, MessageBoxImage.Error);
                                                return;
                                        }

                                        string passwordHash = Services.Hash.HashPassword(pbPassword.Password);

                                        var newUser = new Model.Users
                                        {
                                                Username = tbUsername.Text.Trim(),
                                                Email = tbEmail.Text.Trim(),
                                                PasswordHash = passwordHash,
                                                RegistrationDate = DateTime.Now
                                        };

                                        context.Users.Add(newUser);
                                        context.SaveChanges();

                                        MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти в систему.",
                                            "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);

                                        NavigationService.Navigate(new Authorization());
                                }
                        }
                        catch (Exception ex)
                        {
                                MessageBox.Show($"• Ошибка регистрации: {ex.Message}",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                }

                private bool IsValidEmail(string email)
                {
                        try
                        {
                                return email.Contains("@") && email.Contains(".") &&
                                       email.IndexOf("@") < email.LastIndexOf(".");
                        }
                        catch
                        {
                                return false;
                        }
                }

                private void BtnToLogin_Click(object sender, RoutedEventArgs e)
                {
                        NavigationService.Navigate(new Authorization());
                }
        }
}
