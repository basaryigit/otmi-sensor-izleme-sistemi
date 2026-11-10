using otmi_arayuz.Application;
using otmi_arayuz.Domain;

namespace otmi_arayuz;

public sealed class SensorHistoryForm : Form
{
    private readonly ISensorApiClient sensorApiClient;
    private readonly Room room;
    private readonly DataGridView historyTable;
    private readonly Label statusLabel;
    private readonly SensorHistoryChart historyChart;

    public SensorHistoryForm(ISensorApiClient sensorApiClient, Room room)
    {
        this.sensorApiClient = sensorApiClient;
        this.room = room;

        Text = $"{room.oda_adi} - Sensor Gecmisi";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(900, 700);
        Size = new Size(1100, 820);
        BackColor = Color.FromArgb(14, 18, 24);

        Label titleLabel = new()
        {
            Text = room.oda_adi,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(232, 238, 246),
            AutoSize = true,
            Location = new Point(24, 20)
        };

        Label locationLabel = new()
        {
            Text = string.IsNullOrWhiteSpace(room.konum) ? "Konum belirtilmedi" : room.konum,
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(148, 163, 184),
            AutoSize = true,
            Location = new Point(27, 58)
        };

        statusLabel = new Label
        {
            Text = "Kayitlar yukleniyor...",
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = Color.FromArgb(148, 163, 184),
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(ClientSize.Width - 185, 32)
        };

        historyChart = new SensorHistoryChart
        {
            Location = new Point(24, 92),
            Size = new Size(ClientSize.Width - 48, 250),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        historyTable = CreateHistoryTable();
        Controls.Add(titleLabel);
        Controls.Add(locationLabel);
        Controls.Add(statusLabel);
        Controls.Add(historyChart);
        Controls.Add(historyTable);

        Shown += SensorHistoryForm_Shown;
    }

    private DataGridView CreateHistoryTable()
    {
        DataGridView table = new()
        {
            Location = new Point(24, 358),
            Size = new Size(ClientSize.Width - 48, ClientSize.Height - 382),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            BackgroundColor = Color.FromArgb(24, 31, 40),
            BorderStyle = BorderStyle.None,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            EnableHeadersVisualStyles = false
        };

        table.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 54);
        table.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(232, 238, 246);
        table.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        table.DefaultCellStyle.BackColor = Color.FromArgb(24, 31, 40);
        table.DefaultCellStyle.ForeColor = Color.FromArgb(203, 213, 225);
        table.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 64, 85);
        table.DefaultCellStyle.SelectionForeColor = Color.White;
        table.GridColor = Color.FromArgb(51, 65, 85);
        table.RowTemplate.Height = 30;

        table.Columns.Add("timestamp", "Tarih");
        table.Columns.Add("temperature", "Sicaklik");
        table.Columns.Add("humidity", "Nem");
        table.Columns.Add("mq2Analog", "MQ2 Analog");
        table.Columns.Add("mq2Status", "MQ2 Durum");
        table.Columns.Add("mq8Analog", "MQ8 Analog");
        table.Columns.Add("mq8Status", "MQ8 Durum");
        table.Columns[0].FillWeight = 145;
        return table;
    }

    private async void SensorHistoryForm_Shown(object? sender, EventArgs e)
    {
        try
        {
            Task<IReadOnlyList<SensorLog>> logsTask = sensorApiClient.GetSensorHistoryAsync(room.id, 100);
            Task<ThresholdSettings?> settingsTask = sensorApiClient.GetThresholdSettingsAsync();
            IReadOnlyList<SensorLog> logs = await logsTask;
            ThresholdSettings? settings = null;
            try
            {
                settings = await settingsTask;
            }
            catch (Exception settingsError)
            {
                Console.WriteLine("Grafik esik ayarlari alinamadi: " + settingsError.Message);
            }
            if (IsDisposed) return;

            historyChart.SetData(logs, settings);

            historyTable.Rows.Clear();
            foreach (SensorLog log in logs)
            {
                historyTable.Rows.Add(
                    log.timestamp?.ToString("dd.MM.yyyy HH:mm:ss") ?? "-",
                    log.sicaklik.HasValue ? $"{log.sicaklik.Value:0.0} C" : "-",
                    log.nem.HasValue ? $"{log.nem.Value:0.0} %" : "-",
                    log.mq2_analog?.ToString() ?? "-",
                    string.IsNullOrWhiteSpace(log.mq2_durum) ? "-" : log.mq2_durum,
                    log.mq8_analog?.ToString() ?? "-",
                    string.IsNullOrWhiteSpace(log.mq8_durum) ? "-" : log.mq8_durum
                );
            }

            statusLabel.Text = logs.Count == 0 ? "Kayit bulunamadi" : $"Son {logs.Count} kayit";
            statusLabel.ForeColor = logs.Count == 0
                ? Color.FromArgb(248, 113, 113)
                : Color.FromArgb(34, 197, 94);
        }
        catch (Exception ex)
        {
            statusLabel.Text = "Kayitlar alinamadi";
            statusLabel.ForeColor = Color.FromArgb(248, 113, 113);
            MessageBox.Show(
                "Sensor gecmisi alinirken hata olustu.\n\n" + ex.Message,
                "API Hatasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}
