using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CryoConverter.Models;
using CryoConverter.Services;
using System.Collections.ObjectModel;

namespace CryoConverter.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public ObservableCollection<Gas> Gases { get; }
    public ObservableCollection<UnitDisplayItem> Units { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Result))]
    private Gas? _selectedGas;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Result))]
    private UnitDisplayItem? _fromUnit;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Result))]
    private UnitDisplayItem? _toUnit;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Result))]
    private string _inputText = "1";

    [ObservableProperty]
    private bool _isTopmost = true;

    public string Result => CalculateResult();

    public MainViewModel()
    {
        Gases = new ObservableCollection<Gas>(GasDataRepository.GetAllGases());
        Units = new ObservableCollection<UnitDisplayItem>(UnitDisplayItem.GetAll());

        SelectedGas = Gases[0];
        FromUnit = Units[0];
        ToUnit = Units.First(u => u.Unit == MeasurementUnit.SCF);
    }

    private string CalculateResult()
    {
        if (SelectedGas is null || FromUnit is null || ToUnit is null)
            return "--";

        if (!double.TryParse(InputText, out double input) || input < 0)
            return "Invalid input";

        var result = ConversionService.Convert(
            SelectedGas, input, FromUnit.Unit, ToUnit.Unit);

        if (result is null)
            return "N/A";

        return FormatResult(result.Value, ToUnit.Abbreviation);
    }

    private static string FormatResult(double value, string unit)
    {
        string formatted = value switch
        {
            >= 1_000_000 => value.ToString("N0"),
            >= 1_000     => value.ToString("N2"),
            >= 1         => value.ToString("N4"),
            >= 0.01      => value.ToString("N6"),
            _            => value.ToString("G6"),
        };
        return $"{formatted} {unit}";
    }

    [RelayCommand]
    private void SwapUnits()
    {
        (FromUnit, ToUnit) = (ToUnit, FromUnit);
    }

    [RelayCommand]
    private void ToggleTopmost()
    {
        IsTopmost = !IsTopmost;
    }
}

public sealed class UnitDisplayItem
{
    public MeasurementUnit Unit { get; init; }
    public string DisplayName { get; init; } = "";
    public string Abbreviation { get; init; } = "";
    public UnitCategory Category { get; init; }

    public string CategoryName => Category switch
    {
        UnitCategory.LiquidVolume => "Liquid Volume",
        UnitCategory.GasVolume => "Gas Volume",
        UnitCategory.Weight => "Weight",
        _ => ""
    };

    public override string ToString() => DisplayName;

    public static List<UnitDisplayItem> GetAll() => new()
    {
        new() { Unit = MeasurementUnit.Gallons,      DisplayName = "Gallons (liq)",
                Abbreviation = "Gal",   Category = UnitCategory.LiquidVolume },
        new() { Unit = MeasurementUnit.Liters,       DisplayName = "Liters (liq)",
                Abbreviation = "L",     Category = UnitCategory.LiquidVolume },
        new() { Unit = MeasurementUnit.SCF,   DisplayName = "SCF",
                Abbreviation = "SCF",   Category = UnitCategory.GasVolume },
        new() { Unit = MeasurementUnit.Nm3,   DisplayName = "NM3",
                Abbreviation = "NM3",   Category = UnitCategory.GasVolume },
        new() { Unit = MeasurementUnit.Cscf,  DisplayName = "Cscf (100 SCF)",
                Abbreviation = "Cscf",  Category = UnitCategory.GasVolume },
        new() { Unit = MeasurementUnit.Kscf,  DisplayName = "Kscf (1000 SCF)",
                Abbreviation = "Kscf",  Category = UnitCategory.GasVolume },
        new() { Unit = MeasurementUnit.Pounds,       DisplayName = "Lbs",
                Abbreviation = "Lbs",   Category = UnitCategory.Weight },
        new() { Unit = MeasurementUnit.ShortTons,    DisplayName = "Short Ton",
                Abbreviation = "Ton",   Category = UnitCategory.Weight },
        new() { Unit = MeasurementUnit.Kilograms,    DisplayName = "KG",
                Abbreviation = "KG",    Category = UnitCategory.Weight },
        new() { Unit = MeasurementUnit.MetricTonnes, DisplayName = "Metric Ton",
                Abbreviation = "MT",    Category = UnitCategory.Weight },
        new() { Unit = MeasurementUnit.TruckLoad,    DisplayName = "Truck Load (21 ton)",
                Abbreviation = "TL",    Category = UnitCategory.Weight },
    };
}
