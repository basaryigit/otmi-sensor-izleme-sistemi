using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using otmi_arayuz.Application;
using otmi_arayuz.Domain;
using otmi_arayuz.Infrastructure;
namespace otmi_arayuz
{
    public partial class Form1 : Form
    {
        // RENKLER
        private readonly Color arkaPlan = Color.FromArgb(14, 18, 24);
        private readonly Color kartRengi = Color.FromArgb(24, 31, 40);
        private readonly Color baslikRengi = Color.FromArgb(232, 238, 246);
        private readonly Color ikincilYaziRengi = Color.FromArgb(148, 163, 184);
        private readonly Color kenarRengi = Color.FromArgb(51, 65, 85);
        private readonly Color vurguRengi = Color.FromArgb(56, 189, 248);
        private readonly Color normalRengi = Color.FromArgb(34, 197, 94);
        private readonly Color uyariRengi = Color.FromArgb(248, 113, 113);

        // UYARI ESIKLERI
        private double sicaklikUyariEsigi = 45;
        private double nemUyariEsigi = 80;
        private int mq2AnalogUyariEsigi = 1000;
        private int mq8AnalogUyariEsigi = 1000;

        // API
        private static readonly string ApiBaseUrl =
            Environment.GetEnvironmentVariable("OTMI_API_BASE_URL")
            ?? "http://localhost:8000";
        private readonly ISensorApiClient sensorApiClient;
        private readonly SensorAlertEvaluator sensorAlertEvaluator = new();

        // TIMER
        private readonly System.Windows.Forms.Timer sensorTimer = new System.Windows.Forms.Timer();
        private bool sensorGuncelleniyor = false;

        // VERİLER
        private List<Room> odalar = new List<Room>();
        private List<SensorData> sensorVerileri = new List<SensorData>();
        private List<string> uyariGecmisi = new List<string>();
        private HashSet<string> aktifUyariAnahtarlari = new HashSet<string>();

        // KONTROLLER
        private FlowLayoutPanel odaPaneli = null!;
        private Label apiDurumLabel = null!;
        private Label sistemDurumuLabel = null!;
        private Label sistemNedeniLabel = null!;
        private Label sonSensorKayitlariBaslikLabel = null!;
        private Label uyariKayitlariBaslikLabel = null!;
        private DataGridView sonSensorKayitlariTablosu = null!;
        private Panel aktifUyarilarPaneli = null!;
        private Label aktifUyarilarLabel = null!;
        private Panel sistemPanel = null!;
        private readonly ToolTip odaKartToolTip = new();

        // CONSTRUCTOR
        public Form1()
        {
            InitializeComponent();
            sensorApiClient = new SensorApiClient(ApiBaseUrl);
            this.Text = "Sensor Izleme Sistemi";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = arkaPlan;
            this.MinimumSize = new Size(1200, 760);
            this.DoubleBuffered = true;

            // Designer tarafından oluşturulmuş
            // eski kontrolleri kaldır.
            this.Controls.Clear();
            ArayuzuOlustur();

            // Her 2 saniyede bir API'den
            // son sensör verilerini kontrol et.
            sensorTimer.Interval = 2000;
            sensorTimer.Tick += SensorTimer_Tick;
            this.Resize += Form1_Resize;
            this.Shown += Form1_Shown;
        }

        private void Form1_Resize(
            object? sender,
            EventArgs e)
        {
            AltBolumYerlesiminiGuncelle();
        }

        // FORM AÇILDIĞINDA
        private async void Form1_Shown(
            object? sender,
            EventArgs e)
        {
            await EsikAyarlariniGetirAsync();
            await OdalariGetirAsync();
            await SensorVerileriniGetirAsync();
            sensorTimer.Start();
        }

        // TIMER
        private async void SensorTimer_Tick(
            object? sender,
            EventArgs e)
        {
            if (sensorGuncelleniyor)
                return;
            sensorGuncelleniyor = true;
            try
            {
                await SensorVerileriniGetirAsync();
            }
            finally
            {
                sensorGuncelleniyor = false;
            }
        }

        // ODALARI API'DEN GETİR
        private async Task OdalariGetirAsync(bool ekraniGuncelle = true)
        {
            try
            {
                odalar = (await sensorApiClient.GetRoomsAsync()).ToList();
                if (ekraniGuncelle)
                {
                    OdalariGoster();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Odalar alınamadı: " +
                    ex.Message
                );
            }
        }

        // SENSOR VERİLERİNİ API'DEN GETİR
        private async Task SensorVerileriniGetirAsync(bool ekraniGuncelle = true)
        {
            try
            {
                IReadOnlyList<SensorData> sonuc = await sensorApiClient.GetLatestSensorsAsync();

                // API ÇALIŞIYOR
                if (apiDurumLabel != null)
                {
                    apiDurumLabel.Text = "API BAGLANTISI AKTIF";
                    apiDurumLabel.ForeColor = normalRengi;
                }
                if (sonuc != null)
                {
                    sensorVerileri = sonuc.ToList();
                    if (odalar.Count == 0 && ekraniGuncelle)
                    {
                        await OdalariGetirAsync();
                    }
                    if (ekraniGuncelle)
                    {
                        OdalariGoster();
                        SistemDurumunuGuncelle();
                        AktifUyarilariGuncelle();
                    }
                    await SonSensorKayitlariniGetirAsync();
                }
            }
            catch (Exception ex)
            {
                // API BAĞLANTISI YOK
                if (apiDurumLabel != null)
                {
                    apiDurumLabel.Text = "API BAGLANTISI YOK";
                    apiDurumLabel.ForeColor = uyariRengi;
                }
                if (sistemDurumuLabel != null)
                {
                    sistemDurumuLabel.Text = "API BAGLANTISI YOK";
                    sistemDurumuLabel.ForeColor = uyariRengi;
                }
                if (sistemNedeniLabel != null)
                {
                    sistemNedeniLabel.Text = "API sunucusuna ulasilamiyor veya istek zaman asimina ugradi.";
                    sistemNedeniLabel.ForeColor = uyariRengi;
                    odaKartToolTip.SetToolTip(sistemNedeniLabel, sistemNedeniLabel.Text);
                }
                sensorVerileri.Clear();
                if (sonSensorKayitlariTablosu != null)
                {
                    sonSensorKayitlariTablosu.Rows.Clear();
                }
                if (ekraniGuncelle)
                {
                    OdalariGoster();
                    AktifUyarilariGuncelle();
                }
                Console.WriteLine(
                    "API bağlantı hatası: " +
                    ex.Message
                );
            }
        }

        private async Task OdalariVeSensorleriBirlikteGetirAsync()
        {
            await Task.WhenAll(
                OdalariGetirAsync(false),
                SensorVerileriniGetirAsync(false)
            );

            OdalariGoster();
            SistemDurumunuGuncelle();
            AktifUyarilariGuncelle();
        }

        // FORM KAPANIRKEN
        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            sensorTimer.Stop();
            sensorTimer.Dispose();
            sensorApiClient.Dispose();
            odaKartToolTip.Dispose();
            base.OnFormClosed(e);
        }
    }
}
