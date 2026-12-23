namespace Gapy.Domain;

/// <summary>
/// Monetary amount represented as an integer number of minor units (for BRL, centavos).
/// </summary>
public readonly record struct Money(long MinorUnits)
{
    public static Money Zero => new(0);

    public static Money operator +(Money left, Money right) =>
        new(checked(left.MinorUnits + right.MinorUnits));

    public static Money operator -(Money left, Money right) =>
        new(checked(left.MinorUnits - right.MinorUnits));
}
