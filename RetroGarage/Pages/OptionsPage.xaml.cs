using System.Windows.Controls;
using RetroGarage.Models;
namespace RetroGarage.Pages;
public partial class OptionsPage : Page
{
    public OptionsPage(CarConfiguration configuration)
    {
        InitializeComponent();
        DataContext = configuration;
    }
}
