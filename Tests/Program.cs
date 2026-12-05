using MailCopy.Core;

const string bank = "t.tbankovich@tbank.ru";
const string second = "v.veronickovna@tbank.ru";
const string alfa = "v.vladislavovich@alfa.com";
const string vtb = "a.aleksandrov@vtb.ru";
const string exception = "i.ivanov@tbank.ru";

(string Name, string To, string Copy, string Expected)[] cases =
[
    ("Пример 1", "q.qweshnikov@batut.com; w.petrov@alfa.com;", "f.patit@buisness.com;", $"f.patit@buisness.com; {alfa};"),
    ("Пример 2", "t.kogni@acl.com", exception, exception),
    ("Пример 3", $"t.kogni@acl.com; {exception}", $"e.gras@tbank.ru; {bank}; {second}", "e.gras@tbank.ru"),
    ("Пример 4", "z.xcy@email.com", "p.rivet@email.com", "p.rivet@email.com"),
    ("Триггер только в Copy", "", "test@VTB.RU", $"test@VTB.RU; {vtb};"),
    ("Две подстановки", "test@tbank.ru", "", $"{bank}; {second};"),
    ("Адрес уже в To", bank, "", second),
    ("Адрес уже в Copy", "test@tbank.ru", second, $"{second}; {bank};"),
    ("Пустая копия после удаления", exception, $"{bank}; {second};", ""),
    ("Исключение в Copy", "user@alfa.com", $"S.SERGEEV@ALFA.COM; {alfa}", "S.SERGEEV@ALFA.COM"),
    ("Второе исключение Альфы", "a.andreev@alfa.com", alfa, ""),
    ("Два независимых домена", $"{exception}; user@vtb.ru", bank, vtb),
    ("Три активных домена", "x@tbank.ru; y@alfa.com; z@vtb.ru;", "", $"{bank}; {second}; {alfa}; {vtb};"),
    ("Поддомен и похожее имя", "x@mail.alfa.com; x@notvtb.ru;", "", ""),
    ("Пустое письмо", "", "", ""),
    ("Регистр и пробелы", " x@ALFA.COM ", " V.VLADISLAVOVICH@ALFA.COM; ", "V.VLADISLAVOVICH@ALFA.COM"),
    ("Исключение сохраняет To", $"{exception}; {bank};", bank, ""),
    ("Удаление всех вхождений", exception, $"{bank}; {bank.ToUpperInvariant()};", "")
];

int failures = 0;
void Check(string name, Action check)
{
    try { check(); Console.WriteLine($"PASS {name}"); }
    catch (Exception error) { failures++; Console.Error.WriteLine($"FAIL {name}: {error.Message}"); }
}

Email MakeEmail(string to, string copy) =>
    new("from@alfa.com", to, copy, exception, "Тема", "Строка 1\r\nСтрока 2");

foreach (var item in cases)
{
    Check(item.Name, () =>
    {
        var email = MakeEmail(item.To, item.Copy);
        var actual = CopyPolicy.Apply(email);
        if (actual != (email with { Copy = item.Expected }))
            throw new Exception($"Ожидалось Copy «{item.Expected}», получено письмо {actual}");
        if (CopyPolicy.Apply(actual) != actual)
            throw new Exception("Повторная обработка изменила письмо.");
    });
}

(string To, string Copy)[] invalid = [("no-at", ""), ("x@vtb.ru", "bad"), ("a@b.ru;;c@d.ru", ""), ("", "Имя <x@vtb.ru>")];
foreach (var item in invalid)
{
    Check($"Некорректный ввод «{item.To}{item.Copy}»", () =>
    {
        try { CopyPolicy.Apply(MakeEmail(item.To, item.Copy)); }
        catch (FormatException) { return; }
        throw new Exception("Ожидалась ошибка формата.");
    });
}

Console.WriteLine($"Всего: {cases.Length + invalid.Length}, ошибок: {failures}.");
return failures == 0 ? 0 : 1;
