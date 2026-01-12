using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace ProductsStore.Services
{
        public class CartItem : INotifyPropertyChanged
        {
                private int _quantity;

                public int ProductId { get; set; }
                public string ProductName { get; set; }
                public decimal Price { get; set; }
                public BitmapImage Image { get; set; }

                public int Quantity
                {
                        get => _quantity;
                        set
                        {
                                if (_quantity != value)
                                {
                                        _quantity = value;
                                        OnPropertyChanged();
                                        OnPropertyChanged(nameof(TotalPrice));
                                }
                        }
                }

                public decimal TotalPrice => Price * Quantity;

                public event PropertyChangedEventHandler PropertyChanged;

                protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
                {
                        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
                }
        }
}