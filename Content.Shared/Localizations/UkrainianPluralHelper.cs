namespace Content.Shared.Localizations;

/// <summary>
/// Ukrainian plural forms for the MAKEPLURAL and MANY Fluent functions.
/// A string can hold three forms split by '|': one|few|many.
/// </summary>
public static class UkrainianPluralHelper
{
    public static ILocValue FormatMakePlural(LocArgs args)
    {
        var text = ((LocValueString) args.Args[0]).Value;
        var count = args.Args.Count > 1 ? ((LocValueNumber) args.Args[1]).Value : 2.0;

        var forms = text.Split('|');
        if (forms.Length != 3)
            return new LocValueString(text);

        return new LocValueString(forms[GetPluralForm(count)]);
    }

    public static ILocValue FormatMany(LocArgs args)
    {
        var count = ((LocValueNumber) args.Args[1]).Value;

        if (Math.Abs(count - 1) < 0.0001f)
            return (LocValueString) args.Args[0];

        return FormatMakePlural(args);
    }

    /// <summary>
    /// Returns 0 for one, 1 for few and 2 for many.
    /// </summary>
    private static int GetPluralForm(double count)
    {
        var absCount = Math.Abs(count);
        var lastDigit = (int) (absCount % 10);
        var lastTwoDigits = (int) (absCount % 100);

        if (lastTwoDigits >= 11 && lastTwoDigits <= 19)
            return 2;

        if (lastDigit == 1)
            return 0;

        if (lastDigit >= 2 && lastDigit <= 4)
            return 1;

        return 2;
    }
}
