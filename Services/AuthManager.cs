using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ProductsStore.Services
{
        public static class AuthManager
        {
                public static bool IsAuthenticated { get; private set; }
                public static int CurrentUserId { get; private set; }
                public static string CurrentUserName { get; private set; }

                static AuthManager()
                {
                        LoadAuth();
                }

                public static void Login(int userId, string userName)
                {
                        CurrentUserId = userId;
                        CurrentUserName = userName;
                        IsAuthenticated = true;
                        SaveAuth();

                        CartManager.LoadCartFromDatabase();
                }

                public static void Logout()
                {
                        CurrentUserId = 0;
                        CurrentUserName = "";
                        IsAuthenticated = false;
                        SaveAuth();
                }

                public static void UpdateUserInfo(string userName)
                {
                        CurrentUserName = userName;
                        SaveAuth();
                }

                private static void SaveAuth()
                {
                        try
                        {
                                string path = "auth.dat";
                                using (var stream = File.Create(path))
                                {
                                        var data = $"{CurrentUserId}|{CurrentUserName}|{IsAuthenticated}";
                                        var bytes = Encoding.UTF8.GetBytes(data);
                                        stream.Write(bytes, 0, bytes.Length);
                                }
                        }
                        catch { }
                }

                private static void LoadAuth()
                {
                        try
                        {
                                if (File.Exists("auth.dat"))
                                {
                                        var data = File.ReadAllText("auth.dat");
                                        var parts = data.Split('|');
                                        if (parts.Length == 3)
                                        {
                                                CurrentUserId = int.Parse(parts[0]);
                                                CurrentUserName = parts[1];
                                                IsAuthenticated = bool.Parse(parts[2]);
                                        }
                                }
                        }
                        catch { }
                }
        }
}