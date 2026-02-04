using CryoConverter.Models;

namespace CryoConverter.Services;

public static class ConversionService
{
    public static double? Convert(Gas gas, double inputValue,
                                  MeasurementUnit fromUnit,
                                  MeasurementUnit toUnit)
    {
        if (inputValue == 0) return 0;

        if (!gas.PerPound.TryGetValue(fromUnit, out double fromFactor) ||
            !gas.PerPound.TryGetValue(toUnit, out double toFactor))
            return null;

        if (fromFactor == 0) return null;

        double pounds = inputValue / fromFactor;
        return pounds * toFactor;
    }
}
