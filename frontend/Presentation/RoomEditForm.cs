using otmi_arayuz.Domain;

namespace otmi_arayuz;

public sealed class RoomEditForm : Form
{
    private readonly TextBox roomNameTextBox;
    private readonly TextBox locationTextBox;

    public string RoomName => roomNameTextBox.Text.Trim();
    public string LocationName => locationTextBox.Text.Trim();

    public RoomEditForm(Room room)
    {
        Text = "Oda Duzenle";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(440, 245);
        BackColor = Color.FromArgb(14, 18, 24);
        AutoScaleMode = AutoScaleMode.Dpi;

        TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            ColumnCount = 1,
            RowCount = 6
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        Label roomNameLabel = CreateLabel("Oda adi");
        roomNameTextBox = CreateTextBox(room.oda_adi);
        Label locationLabel = CreateLabel("Konum");
        locationTextBox = CreateTextBox(room.konum);

        FlowLayoutPanel buttons = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false
        };
        Button saveButton = CreateButton("KAYDET", DialogResult.None, Color.FromArgb(8, 145, 178));
        Button cancelButton = CreateButton("IPTAL", DialogResult.Cancel, Color.FromArgb(71, 85, 105));
        saveButton.Click += SaveButton_Click;
        buttons.Controls.Add(saveButton);
        buttons.Controls.Add(cancelButton);

        layout.Controls.Add(roomNameLabel, 0, 0);
        layout.Controls.Add(roomNameTextBox, 0, 1);
        layout.Controls.Add(locationLabel, 0, 2);
        layout.Controls.Add(locationTextBox, 0, 3);
        layout.Controls.Add(buttons, 0, 5);
        Controls.Add(layout);

        AcceptButton = saveButton;
        CancelButton = cancelButton;
    }

    private static Label CreateLabel(string text) => new()
    {
        Text = text,
        Dock = DockStyle.Fill,
        ForeColor = Color.FromArgb(203, 213, 225),
        Font = new Font("Segoe UI", 9, FontStyle.Bold),
        TextAlign = ContentAlignment.MiddleLeft,
        AutoEllipsis = true
    };

    private static TextBox CreateTextBox(string text) => new()
    {
        Text = text ?? string.Empty,
        Dock = DockStyle.Fill,
        Font = new Font("Segoe UI", 10),
        MaxLength = 100
    };

    private static Button CreateButton(string text, DialogResult result, Color backgroundColor) => new()
    {
        Text = text,
        DialogResult = result,
        Size = new Size(92, 32),
        BackColor = backgroundColor,
        ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        Font = new Font("Segoe UI", 8, FontStyle.Bold),
        Margin = new Padding(8, 0, 0, 0)
    };

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(RoomName))
        {
            MessageBox.Show("Oda adi bos olamaz.", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            roomNameTextBox.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
