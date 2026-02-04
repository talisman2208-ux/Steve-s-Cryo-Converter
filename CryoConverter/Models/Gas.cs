namespace CryoConverter.Models;

public sealed class Gas
{
    public required string Symbol { get; init; }
    public required string Name { get; init; }
    public required string Formula { get; init; }
    public required double MolecularWeight { get; init; }
    public required Dictionary<MeasurementUnit, double> PerPound { get; init; }

    public override string ToString() => $"{Symbol} - {Name}";
}
