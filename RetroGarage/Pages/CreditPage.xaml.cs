using System.Windows.Controls;
using RetroGarage.Models;
namespace RetroGarage.Pages;
public partial class CreditPage : Page
{
    public CreditPage(CarConfiguration configuration)
    {
        InitializeComponent();
        DataContext = configuration;
    }
}