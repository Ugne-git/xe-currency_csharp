namespace XePlaywrightBDD.Types;

public enum CurrencyCode
{
    USD,
    EUR,
    GBP,
    JPY,
    AUD,
    CAD,
    CHF,
    CNY,
    INR,
    DKK,
    SEK,
    NOK,
    NZD,
    MXN,
    SGD,
    HKD,
    KRW,
    TRY,
    RUB,
    BRL,
    ZAR,
    PLN,
    THB,
    MYR,
    IDR
}

public static class CurrencyNames
{
    private static readonly Dictionary<CurrencyCode, string> Names = new()
    {
        { CurrencyCode.USD, "US Dollar" },
        { CurrencyCode.EUR, "Euro" },
        { CurrencyCode.GBP, "British Pound" },
        { CurrencyCode.JPY, "Japanese Yen" },
        { CurrencyCode.AUD, "Australian Dollar" },
        { CurrencyCode.CAD, "Canadian Dollar" },
        { CurrencyCode.CHF, "Swiss Franc" },
        { CurrencyCode.CNY, "Chinese Yuan Renminbi" },
        { CurrencyCode.INR, "Indian Rupee" },
        { CurrencyCode.DKK, "Danish Krone" },
        { CurrencyCode.SEK, "Swedish Krona" },
        { CurrencyCode.NOK, "Norwegian Krone" },
        { CurrencyCode.NZD, "New Zealand Dollar" },
        { CurrencyCode.MXN, "Mexican Peso" },
        { CurrencyCode.SGD, "Singapore Dollar" },
        { CurrencyCode.HKD, "Hong Kong Dollar" },
        { CurrencyCode.KRW, "South Korean Won" },
        { CurrencyCode.TRY, "Turkish Lira" },
        { CurrencyCode.RUB, "Russian Ruble" },
        { CurrencyCode.BRL, "Brazilian Real" },
        { CurrencyCode.ZAR, "South African Rand" },
        { CurrencyCode.PLN, "Polish Zloty" },
        { CurrencyCode.THB, "Thai Baht" },
        { CurrencyCode.MYR, "Malaysian Ringgit" },
        { CurrencyCode.IDR, "Indonesian Rupiah" }
    };

    public static string GetName(CurrencyCode code) => Names[code];
    
    public static string GetDisplayName(CurrencyCode code) => $"{code} – {GetName(code)}";
}
