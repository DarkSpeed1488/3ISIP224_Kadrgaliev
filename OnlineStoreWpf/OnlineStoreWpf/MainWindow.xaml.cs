using System.Windows;
using OnlineStoreWpf.Pages;

namespace OnlineStoreWpf
{
    public partial class MainWindow : Window
    {
        private void CatalogButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CatalogPage());
        }
        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CartPage());
        }
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new CatalogPage());
        }
    }
}