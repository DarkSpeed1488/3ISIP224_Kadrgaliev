using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
namespace OnlineStoreWpf.Pages;

public partial class CheckoutPage : Page
{
    public CheckoutPage()
    {
        InitializeComponent();
        var cartItems = Core.Context.CartItems.Include(item => item.Product).ToList();
        OrderList.ItemsSource = cartItems;
        decimal total = cartItems.Sum(item => item.Product.Price * item.Quantity);
        TotalText.Text = $"Итого: {total.ToString("#,0.##", CultureInfo.GetCultureInfo("ru-RU"))} ₽";
    }
    private void PlaceOrder_Click(object sender, RoutedEventArgs e)
    {
        string fullName = FullNameBox.Text.Trim();
        string email = EmailBox.Text.Trim();
        string address = DeliveryAddressBox.Text.Trim();
        if (fullName == "" || email == "" || address == "")
        {
            MessageBox.Show("Заполни ФИО, почту и адрес доставки.");
            return;
        }
        var cartItems = Core.Context.CartItems.Include(item => item.Product).ToList();
        if (cartItems.Count == 0)
        {
            MessageBox.Show("Корзина пуста.");
            return;
        }
        var order = new Order
        {
            FullName = fullName,
            Email = email,
            DeliveryAddress = address
        };
        foreach (var item in cartItems)
        {
            order.OrderItems.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.Product.Price
            });
        }
        Core.Context.Orders.Add(order);
        Core.Context.CartItems.RemoveRange(cartItems);
        Core.Context.SaveChanges();
        MessageBox.Show("Заказ успешно оформлен.");
        NavigationService?.Navigate(new CartPage());
    }
}