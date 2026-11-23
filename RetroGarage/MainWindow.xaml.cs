using RetroGarage.Models;
using RetroGarage.Pages;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
namespace RetroGarage;
public partial class MainWindow : Window
{
    private readonly CarConfiguration configuration = new();
    private readonly Page[] pages;
    private readonly string[] stepNames =
    {
        "Модель и двигатель",
        "Цвет и опции",
        "Стоимость",
        "Кредит",
        "Заявка"
    };

    private int currentStep;
    private bool navigating;
    private bool submitted;
    public MainWindow()
    {
        InitializeComponent();
        Rect area = SystemParameters.WorkArea;
        Width = Math.Min(1100, area.Width);
        Height = Math.Min(760, area.Height);
        MinWidth = Math.Min(640, area.Width);
        MinHeight = Math.Min(480, area.Height);
        DataContext = configuration;
        pages = new Page[]
        {
            new ModelPage(configuration),
            new OptionsPage(configuration),
            new SummaryPage(configuration),
            new CreditPage(configuration),
            new ApplicationPage(configuration)
        };
        configuration.PropertyChanged += (_, _) =>
        {
            submitted = false;
            UpdateNavigation();
        };
        ShowStep(0);
    }
    private void ShowStep(int step)
    {
        currentStep = step;
        navigating = true;
        PageFrame.Navigate(pages[step]);
        navigating = false;
        StepLabel.Text = $"Шаг {step + 1} из 5 · {stepNames[step]}";
        StepProgress.Value = step + 1;
        UpdateNavigation();
    }
    private void UpdateNavigation()
    {
        BackButton.IsEnabled = currentStep > 0;
        NextButton.Content = currentStep == 4 ? "Оформить заявку" : "Далее";
        NextButton.IsEnabled = currentStep != 4 || (configuration.CanSubmit && !submitted);
    }
    private void Next_Click(object sender, RoutedEventArgs e)
    {
        if (currentStep < 4)
        {
            ShowStep(currentStep + 1);
            return;
        }
        if (!configuration.CanSubmit || submitted) return;
        try
        {
            string path = ApplicationWriter.Save(configuration);
            submitted = true;
            UpdateNavigation();
            MessageBox.Show(this, "Заявка оформлена и сохранена на этом компьютере." + "\n\n" + path, "Заявка готова", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Не удалось сохранить заявку. " + "Проверьте доступ к папке «Документы»." + "\n" + ex.Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    private void Back_Click(object sender, RoutedEventArgs e)
    {
        if (currentStep == 4 && !configuration.CanSubmit)
        {
            MessageBoxResult result = MessageBox.Show(this, "Заявка заполнена не полностью или содержит ошибки. " + "Она не будет оформлена.\n\n" + "Вернуться к настройкам? " + "Поля сохранятся до закрытия программы; " + "при закрытии несохранённые данные будут потеряны.", "Незавершённая заявка", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;
        }
        if (currentStep > 0)
        {
            ShowStep(currentStep - 1);
        }
    }
    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        if (currentStep == 4 && !submitted)
        {
            MessageBoxResult result = MessageBox.Show(this, "Заявка ещё не сохранена. " + "При закрытии введённые данные будут потеряны. " + "Закрыть программу?", "Закрытие", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            e.Cancel = result != MessageBoxResult.Yes;
        }
    }
    private void PageFrame_Navigating(object sender, NavigatingCancelEventArgs e)
    {
        if (!navigating)
        {
            e.Cancel = true;
        }
    }
}