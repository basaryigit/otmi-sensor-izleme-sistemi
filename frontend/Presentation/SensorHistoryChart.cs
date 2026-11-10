using System.Drawing.Drawing2D;
using otmi_arayuz.Domain;

namespace otmi_arayuz;

public sealed class SensorHistoryChart : Control
{
    private readonly ToolTip toolTip = new();
    private List<SensorLog> logs = [];
    private ThresholdSettings? settings;
    private Rectangle plotArea;

    public SensorHistoryChart()
    {
        DoubleBuffered = true;
        BackColor = Color.FromArgb(24, 31, 40);
        ForeColor = Color.FromArgb(203, 213, 225);
        Font = new Font("Segoe UI", 8);
        SetStyle(ControlStyles.ResizeRedraw, true);
        MouseMove += ChartMouseMove;
        MouseLeave += (_, _) => toolTip.Hide(this);
    }

    public void SetData(IReadOnlyList<SensorLog> sensorLogs, ThresholdSettings? thresholdSettings)
    {
        logs = sensorLogs
            .Where(log => log.timestamp.HasValue)
            .OrderBy(log => log.timestamp)
            .ToList();
        settings = thresholdSettings;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.Clear(BackColor);

        plotArea = new Rectangle(58, 34, Math.Max(10, Width - 116), Math.Max(10, Height - 72));
        DrawLegend(graphics);

        if (logs.Count == 0 || !logs.Any(log => log.sicaklik.HasValue || log.nem.HasValue))
        {
            using Brush emptyBrush = new SolidBrush(Color.FromArgb(148, 163, 184));
            string message = "Grafik icin sensor kaydi bulunamadi.";
            SizeF size = graphics.MeasureString(message, Font);
            graphics.DrawString(message, Font, emptyBrush,
                (Width - size.Width) / 2, (Height - size.Height) / 2);
            return;
        }

        (double temperatureMin, double temperatureMax) = GetTemperatureRange();
        DrawGridAndAxes(graphics, temperatureMin, temperatureMax);
        DrawThresholds(graphics, temperatureMin, temperatureMax);
        DrawSeries(graphics, temperatureMin, temperatureMax);
    }

    private void DrawLegend(Graphics graphics)
    {
        using Font legendFont = new("Segoe UI", 8, FontStyle.Bold);
        using Pen temperaturePen = new(Color.FromArgb(248, 113, 113), 3);
        using Pen humidityPen = new(Color.FromArgb(56, 189, 248), 3);
        using Brush textBrush = new SolidBrush(ForeColor);
        graphics.DrawLine(temperaturePen, 18, 17, 40, 17);
        graphics.DrawString("Sicaklik (C)", legendFont, textBrush, 45, 10);
        graphics.DrawLine(humidityPen, 145, 17, 167, 17);
        graphics.DrawString("Nem (%)", legendFont, textBrush, 172, 10);
    }

    private (double Min, double Max) GetTemperatureRange()
    {
        List<double> values = logs.Where(log => log.sicaklik.HasValue)
            .Select(log => log.sicaklik!.Value).ToList();
        if (settings != null) values.Add(settings.sicaklik_ust_sinir);
        if (values.Count == 0) return (0, 50);
        double min = Math.Floor(values.Min() - 3);
        double max = Math.Ceiling(values.Max() + 3);
        return max - min < 10 ? (min, min + 10) : (min, max);
    }

    private void DrawGridAndAxes(Graphics graphics, double temperatureMin, double temperatureMax)
    {
        using Pen gridPen = new(Color.FromArgb(51, 65, 85), 1);
        using Pen borderPen = new(Color.FromArgb(100, 116, 139), 1);
        using Brush textBrush = new SolidBrush(Color.FromArgb(148, 163, 184));

        for (int step = 0; step <= 4; step++)
        {
            float y = plotArea.Top + (plotArea.Height * step / 4f);
            graphics.DrawLine(gridPen, plotArea.Left, y, plotArea.Right, y);
            double temperature = temperatureMax - ((temperatureMax - temperatureMin) * step / 4d);
            double humidity = 100 - (100 * step / 4d);
            graphics.DrawString($"{temperature:0.#}", Font, textBrush, 8, y - 7);
            graphics.DrawString($"{humidity:0}", Font, textBrush, plotArea.Right + 8, y - 7);
        }

        graphics.DrawRectangle(borderPen, plotArea);
        if (logs.FirstOrDefault()?.timestamp is DateTime first)
            graphics.DrawString(first.ToString("dd.MM HH:mm"), Font, textBrush, plotArea.Left, plotArea.Bottom + 7);
        if (logs.LastOrDefault()?.timestamp is DateTime last)
        {
            string lastText = last.ToString("dd.MM HH:mm");
            SizeF size = graphics.MeasureString(lastText, Font);
            graphics.DrawString(lastText, Font, textBrush, plotArea.Right - size.Width, plotArea.Bottom + 7);
        }
    }

    private void DrawThresholds(Graphics graphics, double temperatureMin, double temperatureMax)
    {
        if (settings == null) return;
        using Pen temperatureThreshold = new(Color.FromArgb(248, 113, 113), 1) { DashStyle = DashStyle.Dash };
        using Pen humidityThreshold = new(Color.FromArgb(251, 191, 36), 1) { DashStyle = DashStyle.Dash };
        float temperatureY = MapY(settings.sicaklik_ust_sinir, temperatureMin, temperatureMax);
        float humidityY = MapY(settings.nem_ust_sinir, 0, 100);
        graphics.DrawLine(temperatureThreshold, plotArea.Left, temperatureY, plotArea.Right, temperatureY);
        graphics.DrawLine(humidityThreshold, plotArea.Left, humidityY, plotArea.Right, humidityY);
    }

    private void DrawSeries(Graphics graphics, double temperatureMin, double temperatureMax)
    {
        PointF[] temperaturePoints = CreatePoints(log => log.sicaklik, temperatureMin, temperatureMax);
        PointF[] humidityPoints = CreatePoints(log => log.nem, 0, 100);
        using Pen temperaturePen = new(Color.FromArgb(248, 113, 113), 2.5f);
        using Pen humidityPen = new(Color.FromArgb(56, 189, 248), 2.5f);
        if (temperaturePoints.Length > 1) graphics.DrawLines(temperaturePen, temperaturePoints);
        if (humidityPoints.Length > 1) graphics.DrawLines(humidityPen, humidityPoints);
    }

    private PointF[] CreatePoints(Func<SensorLog, double?> selector, double min, double max)
    {
        if (logs.Count == 0) return [];
        return logs.Select((log, index) => (Value: selector(log), Index: index))
            .Where(item => item.Value.HasValue)
            .Select(item => new PointF(MapX(item.Index), MapY(item.Value!.Value, min, max)))
            .ToArray();
    }

    private float MapX(int index) => logs.Count <= 1
        ? plotArea.Left + (plotArea.Width / 2f)
        : plotArea.Left + (plotArea.Width * index / (float)(logs.Count - 1));

    private float MapY(double value, double min, double max)
    {
        double ratio = Math.Clamp((value - min) / Math.Max(0.001, max - min), 0, 1);
        return plotArea.Bottom - (float)(ratio * plotArea.Height);
    }

    private void ChartMouseMove(object? sender, MouseEventArgs e)
    {
        if (logs.Count == 0 || !plotArea.Contains(e.Location)) return;
        int index = logs.Count == 1
            ? 0
            : (int)Math.Round((e.X - plotArea.Left) * (logs.Count - 1d) / plotArea.Width);
        index = Math.Clamp(index, 0, logs.Count - 1);
        SensorLog log = logs[index];
        string text = $"{log.timestamp:dd.MM.yyyy HH:mm:ss}\n" +
                      $"Sicaklik: {(log.sicaklik.HasValue ? $"{log.sicaklik:0.0} C" : "-")}\n" +
                      $"Nem: {(log.nem.HasValue ? $"{log.nem:0.0} %" : "-")}";
        toolTip.Show(text, this, e.X + 12, e.Y + 12, 1500);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) toolTip.Dispose();
        base.Dispose(disposing);
    }
}
