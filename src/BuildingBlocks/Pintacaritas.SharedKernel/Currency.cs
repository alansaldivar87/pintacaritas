using Pintacaritas.SharedKernel.Domain;

namespace Pintacaritas.SharedKernel;

public sealed class Currency : ValueObject
{
    public static readonly Currency Mxn = new("MXN");
    public static readonly Currency Usd = new("USD");
    public static readonly Currency Eur = new("EUR");

    private static readonly HashSet<string> KnownCodes = new(StringComparer.Ordinal) { "MXN", "USD", "EUR" };

    public string Code { get; }

    private Currency(string code)
    {
        Code = code;
    }

    public static Currency FromCode(string code)
    {
        Guard.AgainstNullOrWhiteSpace(code);
        var upper = code.ToUpperInvariant();
        if (!KnownCodes.Contains(upper))
        {
            throw new ArgumentException($"Unknown currency code '{code}'.", nameof(code));
        }
        return upper switch
        {
            "MXN" => Mxn,
            "USD" => Usd,
            "EUR" => Eur,
            _ => throw new ArgumentException($"Unknown currency code '{code}'.", nameof(code)),
        };
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Code;
    }

    public override string ToString() => Code;
}
