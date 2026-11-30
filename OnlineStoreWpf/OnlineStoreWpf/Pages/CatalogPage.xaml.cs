using System.Windows;
using System.Windows.Controls;
using System.IO;

namespace OnlineStoreWpf.Pages
{
    public partial class CatalogPage : Page
    {
        public CatalogPage()
        {
            InitializeComponent();
            string imagesFolder = @"C:\Программы\С#\OnlineStoreWpf\OnlineStoreWpf\Images\";
            var newProducts = new[]
            {
                (Name: "Клавиатура Wooting Two HE", Price: 31999m, Photo: "keyboard.jpg"),
                (Name: "Мышь Logitech MX Master 4", Price: 10999m, Photo: "mouse.jpg"),
                (Name: "Монитор ASUS ROG Swift OLED 26.5″", Price: 129999m, Photo: "monitor.jpg"),
                (Name: "Видеокарта ASUS GeForce RTX 5090 ROG Astral Edition 20", Price: 1199999m, Photo: "graphics_card.jpg"),
                (Name: "Ноутбук Lenovo ThinkPad X1 Carbon Gen 13 Aura Edition 14″", Price: 239999m, Photo: "laptop.jpg")
            };
            foreach (var item in newProducts)
            {
                if (Core.Context.Products.Any(product => product.Name == item.Name))
                    continue;
                Core.Context.Products.Add(new Product
                {
                    Name = item.Name,
                    Price = item.Price,
                    ImageData = File.ReadAllBytes(Path.Combine(imagesFolder, item.Photo))
                });
            }
            Core.Context.SaveChanges();
            var products = Core.Context.Products.ToList();
            ProductList.ItemsSource = products;
        }
        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is Product product)
            {
                var cartItem = Core.Context.CartItems.FirstOrDefault(item => item.ProductId == product.ProductId);
                if (cartItem == null)
                {
                    Core.Context.CartItems.Add(new CartItem
                    {
                        ProductId = product.ProductId,
                        Quantity = 1
                    });
                }
                else
                {
                    cartItem.Quantity++;
                }
                Core.Context.SaveChanges();
            }
        } 
    }
}