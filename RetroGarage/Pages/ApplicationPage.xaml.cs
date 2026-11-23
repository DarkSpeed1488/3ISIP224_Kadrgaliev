using System.Windows.Controls;
using RetroGarage.Models;
namespace RetroGarage.Pages;
public partial class ApplicationPage : Page
{
    public ApplicationPage(CarConfiguration configuration)
    {
        InitializeComponent();
        DataContext = configuration;
    }
}