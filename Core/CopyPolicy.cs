using System.Net.Mail;

namespace MailCopy.Core;

public sealed record Email(string From, string To, string Copy, string BlindCopy, string Title, string Body);

public static class CopyPolicy
{
    private sealed record Rule(string Domain, string[] Exceptions, string[] Additions);

    private static readonly Rule[] Rules =
    [
        new("tbank.ru", ["i.ivanov@tbank.ru"], ["t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru"]),
        new("alfa.com", ["s.sergeev@alfa.com", "a.andreev@alfa.com"], ["v.vladislavovich@alfa.com"]),
        new("vtb.ru", [], ["a.aleksandrov@vtb.ru"])
    ];

    private static readonly StringComparer Comparer = StringComparer.OrdinalIgnoreCase;

    public static Email Apply(Email email)
    {
        var to = Parse(email.To, "To");
        var copy = Parse(email.Copy, "Copy");
        var original = to.Concat(copy).ToHashSet(Comparer);
        var domains = original.Select(address => address[(address.LastIndexOf('@') + 1)..]).ToHashSet(Comparer);

        foreach (var rule in Rules.Where(rule => domains.Contains(rule.Domain)))
        {
            if (rule.Exceptions.Any(original.Contains))
                copy.RemoveAll(address => rule.Additions.Contains(address, Comparer));
            else
                copy.AddRange(rule.Additions.Where(address => !original.Contains(address)));
        }

        var formatted = string.Join("; ", copy);
        return email with { Copy = copy.Count > 1 ? formatted + ";" : formatted };
    }

    private static List<string> Parse(string field, string name)
    {
        var addresses = new List<string>();
        if (string.IsNullOrWhiteSpace(field)) return addresses;

        var parts = field.Trim().Split(';').AsSpan();
        if (parts[^1].Length == 0) parts = parts[..^1];

        foreach (var part in parts)
        {
            var value = part.Trim();
            if (!MailAddress.TryCreate(value, out var parsed) || parsed.Address != value || !value.Contains('@'))
                throw new FormatException($"Проверьте поле {name}. Ожидается адрес вида name@domain или список через точку с запятой. Ошибка в «{value}».");
            addresses.Add(value);
        }
        return addresses;
    }
}
