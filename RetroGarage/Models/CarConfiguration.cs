using System.ComponentModel;
using System.Net.Mail;
namespace RetroGarage.Models;
public class PriceItem
{
    public string Name { get; }
    public decimal Price { get; }
    public PriceItem(string name, decimal price)
    {
        Name = name;
        Price = price * 33m;
    }
}
public class CarModel : PriceItem
{
    public string Description { get; }
    public List<PriceItem> Engines { get; }
    public CarModel(string name, decimal price, string description, params PriceItem[] engines)
        : base(name, price)
    {
        Description = description;
        Engines = new List<PriceItem>(engines);
    }
}
public class ExtraOption : PriceItem, INotifyPropertyChanged
{
    private bool isSelected;
    public bool IsSelected
    {
        get => isSelected;
        set
        {
            if (isSelected == value) return;
            isSelected = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
        }
    }
    public ExtraOption(string name, decimal price)
        : base(name, price)
    {
    }
    public event PropertyChangedEventHandler? PropertyChanged;
}
public class CarConfiguration : INotifyPropertyChanged
{
    public List<CarModel> Models { get; } = new()
    {
        new CarModel("ГАЗ-21 «Волга»", 1800000m, "1965 · советский седан",
        new PriceItem("2.4 л · 75 л.с.", 0m),
        new PriceItem("2.4 л · 85 л.с.", 120000m)),
        new CarModel("Ford Mustang", 2500000m, "1967 · американское купе",
        new PriceItem("3.3 л · 120 л.с.", 0m),
        new PriceItem("V8 4.7 л · 225 л.с.", 650000m)),
        new CarModel("Volkswagen Beetle", 1600000m, "1973 · немецкий компакт",
        new PriceItem("1.2 л · 34 л.с.", 0m),
        new PriceItem("1.6 л · 50 л.с.", 180000m))
    };
    public List<PriceItem> Colors { get; } = new()
    {
        new PriceItem("Слоновая кость", 0m),
        new PriceItem("Чёрный", 40000m),
        new PriceItem("Вишнёвый", 70000m),
        new PriceItem("Небесно-голубой", 60000m)
    };
    public List<ExtraOption> Options { get; } = new()
    {
        new ExtraOption("Кожаный салон", 180000m),
        new ExtraOption("Кондиционер", 120000m),
        new ExtraOption("Радио с Bluetooth", 35000m),
        new ExtraOption("Белые боковины шин", 45000m)
    };
    public List<int> LoanTerms { get; } = Enumerable.Range(12, 85).ToList();
    private CarModel selectedModel;
    private PriceItem selectedEngine;
    private PriceItem selectedColor;
    private int downPaymentPercent = 20;
    private int loanMonths = 36;
    private string customerName = "";
    private string phone = "";
    private string email = "";
    public CarConfiguration()
    {
        selectedModel = Models[0];
        selectedEngine = selectedModel.Engines[0];
        selectedColor = Colors[0];
        foreach (ExtraOption option in Options)
        {
            option.PropertyChanged += (_, _) => Refresh();
        }
    }
    public CarModel SelectedModel
    {
        get => selectedModel;
        set
        {
            if (value == null || value == selectedModel) return;
            selectedModel = value;
            selectedEngine = value.Engines[0];
            Refresh();
        }
    }
    public List<PriceItem> AvailableEngines => SelectedModel.Engines;
    public PriceItem SelectedEngine
    {
        get => selectedEngine;
        set
        {
            if (value == null || !AvailableEngines.Contains(value)) return;
            selectedEngine = value;
            Refresh();
        }
    }
    public PriceItem SelectedColor
    {
        get => selectedColor;
        set
        {
            if (value == null) return;
            selectedColor = value;
            Refresh();
        }
    }
    public int DownPaymentPercent
    {
        get => downPaymentPercent;
        set
        {
            downPaymentPercent = Math.Clamp(value, 0, 100);
            Refresh();
        }
    }
    public int LoanMonths
    {
        get => loanMonths;
        set
        {
            loanMonths = Math.Clamp(value, 12, 96);
            Refresh();
        }
    }
    public string CustomerName
    {
        get => customerName;
        set
        {
            customerName = value ?? "";
            Refresh();
        }
    }
    public string Phone
    {
        get => phone;
        set
        {
            phone = value ?? "";
            Refresh();
        }
    }
    public string Email
    {
        get => email;

        set
        {
            email = value ?? "";
            Refresh();
        }
    }
    public decimal OptionsPrice => Options.Where(option => option.IsSelected).Sum(option => option.Price);
    public decimal TotalPrice => SelectedModel.Price + SelectedEngine.Price + SelectedColor.Price + OptionsPrice;
    public decimal DownPayment => Math.Round(TotalPrice * DownPaymentPercent / 100m, 2);
    public decimal LoanAmount => TotalPrice - DownPayment;
    public decimal MonthlyPayment => Math.Round(LoanAmount / LoanMonths, 2);
    public string OptionsDescription => Options.Any(option => option.IsSelected) ? string.Join(", ", Options.Where(option => option.IsSelected).Select(option => option.Name)): "не выбраны";
    public bool IsNameValid => CustomerName.Trim().Length >= 2;
    public bool IsPhoneValid => Phone.Length >= 10 && Phone.Length <= 15 && Phone.All(symbol => symbol >= '0' && symbol <= '9');
    public bool IsEmailValid => Email.Length >= 6 && Email.Length <= 254 && Email == Email.Trim() && MailAddress.TryCreate(Email, out var address) && address.Address == Email && address.Host.Contains('.') && !address.Host.EndsWith('.');
    public bool CanSubmit => IsNameValid && IsPhoneValid && IsEmailValid;
    public string NameError => IsNameValid ? "" : "Введите имя: минимум 2 символа.";
    public string PhoneError => IsPhoneValid ? "" : "Введите от 10 до 15 цифр без +, пробелов и скобок.";
    public string EmailError => IsEmailValid ? "" : "Введите адрес вида name@example.com.";
    public event PropertyChangedEventHandler? PropertyChanged;
    public void Refresh()
    {
        PropertyChanged?.Invoke( this, new PropertyChangedEventArgs(""));
    }
}