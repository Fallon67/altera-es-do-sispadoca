using System.Drawing;

namespace SisPadoca.UI;

public class DialogBase : Form
{
    protected readonly TableLayoutPanel Fields = new();
    protected readonly Button SaveButton = new() { Text = "Salvar", DialogResult = DialogResult.None, Width = 110, Height = 36 };
    protected readonly Button CancelActionButton = new() { Text = "Cancelar", DialogResult = DialogResult.Cancel, Width = 110, Height = 36 };

    public DialogBase(string title, int width = 620, int height = 650)
    {
        Text = title;
        Size = new Size(width, height);
        MinimumSize = new Size(width, height);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(19, 23, 29);
        ForeColor = Color.Gainsboro;
        Font = new Font("Segoe UI", 10);
        Fields.Dock = DockStyle.Fill;
        Fields.Padding = new Padding(22);
        Fields.ColumnCount = 2;
        Fields.AutoScroll = true;
        Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Fields.AutoSize = true;
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 60, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(10) };
        StyleButton(SaveButton, Color.FromArgb(190, 45, 45));
        StyleButton(CancelActionButton, Color.FromArgb(65, 75, 85));
        buttons.Controls.Add(CancelActionButton);
        buttons.Controls.Add(SaveButton);
        Controls.Add(Fields);
        Controls.Add(buttons);
        AcceptButton = SaveButton;
        CancelActionButton.DialogResult = DialogResult.Cancel;
    }

    protected void AddField(string caption, Control control)
    {
        int row = Fields.RowCount++;
        Fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
        var label = new Label { Text = caption, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(3, 5, 3, 5);
        Fields.Controls.Add(label, 0, row);
        Fields.Controls.Add(control, 1, row);
    }

    protected static TextBox TextBox() => new() { BorderStyle = BorderStyle.FixedSingle };
    protected static void StyleButton(Button button, Color color)
    {
        button.BackColor = color;
        button.ForeColor = Color.White;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
    }
}
