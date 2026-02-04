namespace CryoConverter.Models;

public enum UnitCategory
{
    LiquidVolume,
    GasVolume,
    Weight
}

public enum MeasurementUnit
{
    // Weight
    Pounds,
    ShortTons,
    Kilograms,
    MetricTonnes,
    TruckLoad,

    // Liquid volume
    Gallons,
    Liters,

    // Gas volume
    SCF,
    Nm3,
    Cscf,
    Kscf
}
