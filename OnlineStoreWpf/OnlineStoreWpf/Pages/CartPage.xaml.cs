using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

namespace OnlineStoreWpf.Pages
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            CartList.ItemsSource = Core.Context.CartItems.Include(item => item.Product).ToList();
        }
        private void CheckoutButton_Click(object sender, RoutedEventArgs e)
        {
            if (CartList.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста.");
                return;
            }
            NavigationService?.Navigate(new CheckoutPage());
        }
    }
}