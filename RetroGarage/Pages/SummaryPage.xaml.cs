using System.Windows.Controls;
using RetroGarage.Models;
namespace RetroGarage.Pages;
public partial class SummaryPage : Page
{
    public SummaryPage(CarConfiguration configuration)
    {
        InitializeComponent();
        DataContext = configuration;
    }
}