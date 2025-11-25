using System.Text;
using System.Text.RegularExpressions;

namespace ECommerce.Domain.Utils;

public static partial class UrlSlugger
{
    public static string GenerateSlug(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return string.Empty;
        }

        input = input.ToLowerInvariant();
        input = RemoveDiacritics(input);
        input = MyRegex().Replace(input, "");
        input = MyRegex1().Replace(input, "-").Trim();
        input = MyRegex2().Replace(input, "-");

        return input;
    }

    private static string RemoveDiacritics(string text)
    {
        var normalizedString = text.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder();

        foreach (var c in from c in normalizedString
                 let unicodeCategory = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c)
                 where unicodeCategory != System.Globalization.UnicodeCategory.NonSpacingMark
                 select c)
        {
            stringBuilder.Append(c);
        }

        return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
    }

    [GeneratedRegex(@"[^a-z0-9\s-]")]
    private static partial Regex MyRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex MyRegex1();

    [GeneratedRegex(@"-+")]
    private static partial Regex MyRegex2();
}