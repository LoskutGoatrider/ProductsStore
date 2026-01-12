using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ProductsStore.Services
{
        public static class CartManager
        {
                private static ObservableCollection<CartItem> _cartItems = new ObservableCollection<CartItem>();

                public static ObservableCollection<CartItem> CartItems => _cartItems;

                public static void AddToCart(int productId, string productName, decimal price, BitmapImage image)
                {
                        var existingItem = _cartItems.FirstOrDefault(item => item.ProductId == productId);

                        if (existingItem != null)
                        {
                                existingItem.Quantity++;
                        }
                        else
                        {
                                _cartItems.Add(new CartItem
                                {
                                        ProductId = productId,
                                        ProductName = productName,
                                        Price = price,
                                        Image = image,
                                        Quantity = 1
                                });
                        }

                        SaveCartToDatabase();
                }

                public static void RemoveFromCart(int productId)
                {
                        var item = _cartItems.FirstOrDefault(i => i.ProductId == productId);
                        if (item != null)
                        {
                                _cartItems.Remove(item);
                                SaveCartToDatabase();
                        }
                }

                public static void UpdateQuantity(int productId, int newQuantity)
                {
                        if (newQuantity <= 0)
                        {
                                RemoveFromCart(productId);
                                return;
                        }

                        var item = _cartItems.FirstOrDefault(i => i.ProductId == productId);
                        if (item != null)
                        {
                                item.Quantity = newQuantity;
                                SaveCartToDatabase();
                        }
                }

                public static void ClearCart()
                {
                        _cartItems.Clear();
                        SaveCartToDatabase();
                }

                public static int GetUniqueProductsCount()
                {
                        return _cartItems.Count;
                }

                public static decimal GetTotalPrice()
                {
                        return _cartItems.Sum(item => item.TotalPrice);
                }

                public static int GetTotalItemsCount()
                {
                        return _cartItems.Sum(item => item.Quantity);
                }

                private static void SaveCartToDatabase()
                {
                        try
                        {
                                if (AuthManager.IsAuthenticated)
                                {
                                        using (var context = new Model.ProductsStoreEntities())
                                        {
                                                var existingItems = context.Carts.Where(c => c.UserId == AuthManager.CurrentUserId);
                                                context.Carts.RemoveRange(existingItems);

                                                foreach (var cartItem in _cartItems)
                                                {
                                                        var dbCartItem = new Model.Carts
                                                        {
                                                                UserId = AuthManager.CurrentUserId,
                                                                ProductId = cartItem.ProductId,
                                                                Quantity = cartItem.Quantity
                                                        };
                                                        context.Carts.Add(dbCartItem);
                                                }

                                                context.SaveChanges();
                                        }
                                }
                        }
                        catch (Exception ex)
                        {
                                Console.WriteLine($"Ошибка сохранения корзины в БД: {ex.Message}");
                        }
                }

                public static void LoadCartFromDatabase()
                {
                        try
                        {
                                _cartItems.Clear();

                                if (AuthManager.IsAuthenticated)
                                {
                                        using (var context = new Model.ProductsStoreEntities())
                                        {
                                                var dbCartItems = context.Carts
                                                    .Where(c => c.UserId == AuthManager.CurrentUserId)
                                                    .ToList();

                                                foreach (var dbItem in dbCartItems)
                                                {
                                                        var product = context.Products.FirstOrDefault(p => p.ProductsId == dbItem.ProductId);
                                                        if (product != null)
                                                        {
                                                                BitmapImage image = LoadProductImage(product.ImageUrl);

                                                                _cartItems.Add(new CartItem
                                                                {
                                                                        ProductId = dbItem.ProductId,
                                                                        ProductName = product.Name,
                                                                        Price = product.Price,
                                                                        Image = image,
                                                                        Quantity = dbItem.Quantity
                                                                });
                                                        }
                                                }
                                        }
                                }
                        }
                        catch (Exception ex)
                        {
                                Console.WriteLine($"Ошибка загрузки корзины из БД: {ex.Message}");
                        }
                }

                private static BitmapImage LoadProductImage(string imageFileName)
                {
                        if (string.IsNullOrEmpty(imageFileName))
                                return null;

                        try
                        {
                                string imagesPath = @"C:\4 КУРС\модули\ProductsStore\Images";
                                string fullPath = Path.Combine(imagesPath, imageFileName);

                                if (!File.Exists(fullPath))
                                {
                                        string fileNameWithoutExt = Path.GetFileNameWithoutExtension(imageFileName);
                                        string[] extensionsToTry = { ".png", ".jpg", ".jpeg", ".gif", ".bmp" };

                                        foreach (var ext in extensionsToTry)
                                        {
                                                string alternativePath = Path.Combine(imagesPath, fileNameWithoutExt + ext);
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

                private static BitmapImage LoadBitmapImage(string path)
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

                public static SolidColorBrush GetStatusColor(int statusId)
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
        }
}