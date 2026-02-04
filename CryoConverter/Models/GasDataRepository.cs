namespace CryoConverter.Models;

public static class GasDataRepository
{
    private const double LbPerLb = 1.0;
    private const double ShortTonsPerLb = 1.0 / 2000.0;
    private const double KgPerLb = 0.45359237;
    private const double MetricTonnesPerLb = 0.00045359237;
    private const double TruckLoadsPerLb = 1.0 / 42000.0; // 1 truck load = 21 short tons = 42,000 lb

    public static IReadOnlyList<Gas> GetAllGases()
    {
        return new List<Gas>
        {
            CreateGas("N2",  "Nitrogen",        "N\u2082",   28.014,
                      scf: 13.80,   nm3: 0.3627,  gal: 0.1481,  lit: 0.5606),
            CreateGas("O2",  "Oxygen",          "O\u2082",   32.00,
                      scf: 12.076,  nm3: 0.3174,  gal: 0.1050,  lit: 0.3977),
            CreateGas("Ar",  "Argon",           "Ar",         39.948,
                      scf: 9.671,   nm3: 0.2543,  gal: 0.0860,  lit: 0.3255),
            CreateGas("CO2", "Carbon Dioxide",  "CO\u2082",   44.01,
                      scf: 8.743,   nm3: 0.2294,  gal: 0.1181,  lit: 0.4469),
            CreateGas("He",  "Helium",          "He",          4.003,
                      scf: 96.654,  nm3: 2.679,   gal: 0.9590,  lit: 3.6300),
            CreateGas("H2",  "Hydrogen",        "H\u2082",     2.016,
                      scf: 192.00,  nm3: 5.437,   gal: 1.6930,  lit: 6.4090),
            CreateGas("Ne",  "Neon",            "Ne",          20.18,
                      scf: 19.18,   nm3: 0.5039,  gal: 0.0993,  lit: 0.3758),
            CreateGas("Kr",  "Krypton",         "Kr",          83.80,
                      scf: 4.60,    nm3: 0.1210,  gal: 0.0496,  lit: 0.1879),
            CreateGas("Xe",  "Xenon",           "Xe",         131.29,
                      scf: 2.93,    nm3: 0.0772,  gal: 0.0392,  lit: 0.1484),
            CreateGas("N2O", "Nitrous Oxide",   "N\u2082O",    44.01,
                      scf: 8.73,    nm3: 0.2297,  gal: 0.1550,  lit: 0.5870),
            CreateGas("CH4", "Methane",         "CH\u2084",    16.04,
                      scf: 24.04,   nm3: 0.6320,  gal: 0.1428,  lit: 0.5405),
        };
    }

    private static Gas CreateGas(
        string symbol, string name, string formula, double mw,
        double scf, double nm3, double gal, double lit)
    {
        return new Gas
        {
            Symbol = symbol,
            Name = name,
            Formula = formula,
            MolecularWeight = mw,
            PerPound = new Dictionary<MeasurementUnit, double>
            {
                [MeasurementUnit.Pounds]          = LbPerLb,
                [MeasurementUnit.ShortTons]       = ShortTonsPerLb,
                [MeasurementUnit.Kilograms]       = KgPerLb,
                [MeasurementUnit.MetricTonnes]    = MetricTonnesPerLb,
                [MeasurementUnit.TruckLoad]       = TruckLoadsPerLb,
                [MeasurementUnit.SCF]             = scf,
                [MeasurementUnit.Nm3]             = nm3,
                [MeasurementUnit.Cscf]            = scf / 100.0,
                [MeasurementUnit.Kscf]            = scf / 1000.0,
                [MeasurementUnit.Gallons]         = gal,
                [MeasurementUnit.Liters]          = lit,
            }
        };
    }
}
