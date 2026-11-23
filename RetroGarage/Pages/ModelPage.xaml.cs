using System.Windows.Controls;
using RetroGarage.Models;
namespace RetroGarage.Pages;
public partial class ModelPage : Page
{
    public ModelPage(CarConfiguration configuration)
    {
        InitializeComponent();
        DataContext = configuration;
    }
}