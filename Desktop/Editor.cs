using MailCopy.Core;

namespace MailCopy.Desktop;

internal sealed class Editor : Form
{
    private readonly TextBox from = new();
    private readonly TextBox to = new();
    private readonly TextBox copy = new();
    private readonly TextBox blindCopy = new();
    private readonly TextBox title = new();
    private readonly TextBox body = new() { Multiline = true, ScrollBars = ScrollBars.Vertical };
    private readonly Label status = new() { AutoSize = true };

    public Editor()
    {
        Text = "Правила копии письма";
        MinimumSize = new Size(660, 470);
        ClientSize = new Size(800, 490);
        StartPosition = FormStartPosition.CenterScreen;
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2, RowCount = 8
        };
        Controls.Add(layout);
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        (string Label, TextBox Input)[] fields =
        [
            ("От кого (From)", from), ("Кому (To)", to), ("Копия (Copy)", copy),
            ("Скрытая копия (BlindCopy)", blindCopy), ("Тема (Title)", title), ("Текст (Body)", body)
        ];
        for (int row = 0; row < fields.Length; row++)
        {
            var (label, input) = fields[row];
            layout.RowStyles.Add(input == body ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(0, 7, 14, 0) }, 0, row);
            input.Dock = DockStyle.Fill;
            input.TextChanged += (_, _) => status.Text = "";
            layout.Controls.Add(input, 1, row);
        }

        to.PlaceholderText = "name@domain.ru; other@domain.ru;";
        var apply = new Button { Text = "Применить правила", AutoSize = true };
        apply.Click += (_, _) => Apply();
        layout.Controls.Add(apply, 1, 6);
        layout.Controls.Add(status, 1, 7);
        Shown += (_, _) => to.Focus();
    }

    private void Apply()
    {
        try
        {
            var email = new Email(from.Text, to.Text, copy.Text, blindCopy.Text, title.Text, body.Text);
            var result = CopyPolicy.Apply(email);
            var changed = copy.Text != result.Copy;
            copy.Text = result.Copy;
            status.Text = changed ? "Поле Copy обновлено." : "Изменений в поле Copy нет.";
        }
        catch (FormatException error)
        {
            MessageBox.Show(this, error.Message, "Проверьте адреса", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
