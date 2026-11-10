using otmi_arayuz.Domain;

namespace otmi_arayuz;

public partial class Form1
{
    private void SistemDurumunuGuncelle()
    {
        if (sistemDurumuLabel == null) return;
        if (sensorVerileri.Count == 0)
        {
            SistemDurumunuAyarla(
                "SENSOR VERISI YOK",
                "Henuz herhangi bir odadan sensor verisi alinmadi.",
                ikincilYaziRengi
            );
            return;
        }

        bool baglantisiOlmayanSensorVar = sensorVerileri.Any(sensor => !SensorAktifMi(sensor));
        bool tehlikeliSensorVar = sensorVerileri.Any(SensorUyarisiVar);

        if (tehlikeliSensorVar)
        {
            List<string> nedenler = sensorVerileri
                .Where(sensor => SensorAktifMi(sensor) && SensorUyarisiVar(sensor))
                .Select(sensor =>
                {
                    IReadOnlyList<string> mesajlar = SensorUyariMesajlari(sensor);
                    string detay = mesajlar.Count > 0
                        ? string.Join(", ", mesajlar)
                        : "Backend tehlikeli durum bildirdi";
                    return $"{sensor.oda_adi}: {detay}";
                })
                .ToList();
            SistemDurumunuAyarla("SISTEM UYARI", string.Join(" | ", nedenler), uyariRengi);
        }
        else if (baglantisiOlmayanSensorVar)
        {
            string odalarMetni = string.Join(
                ", ",
                sensorVerileri.Where(sensor => !SensorAktifMi(sensor)).Select(sensor => sensor.oda_adi)
            );
            SistemDurumunuAyarla(
                "SENSOR BAGLANTISI YOK",
                $"Veri alinamayan odalar: {odalarMetni}",
                uyariRengi
            );
        }
        else
        {
            SistemDurumunuAyarla(
                "SISTEM NORMAL",
                $"Tum sensorler bagli; {sensorVerileri.Count} oda normal izleniyor.",
                normalRengi
            );
        }
    }

    private void SistemDurumunuAyarla(string durum, string neden, Color renk)
    {
        sistemDurumuLabel.Text = durum;
        sistemDurumuLabel.ForeColor = renk;
        sistemNedeniLabel.Text = neden;
        sistemNedeniLabel.ForeColor = renk;
        odaKartToolTip.SetToolTip(sistemNedeniLabel, neden);
    }

    private async Task SonSensorKayitlariniGetirAsync()
    {
        if (sonSensorKayitlariTablosu == null) return;
        try
        {
            IReadOnlyList<SensorLog> logs = await sensorApiClient.GetRecentSensorLogsAsync(20);
            sonSensorKayitlariTablosu.SuspendLayout();

            HashSet<int> gelenKayitIdleri = logs.Select(log => log.id).ToHashSet();
            foreach (DataGridViewRow eskiSatir in sonSensorKayitlariTablosu.Rows
                         .Cast<DataGridViewRow>()
                         .Where(satir => satir.Tag is int id && !gelenKayitIdleri.Contains(id))
                         .ToList())
            {
                sonSensorKayitlariTablosu.Rows.Remove(eskiSatir);
            }

            for (int index = 0; index < logs.Count; index++)
            {
                SensorLog log = logs[index];
                object?[] degerler =
                [
                    log.timestamp?.ToString("dd.MM.yyyy HH:mm:ss") ?? "-",
                    string.IsNullOrWhiteSpace(log.konum) ? "-" : log.konum,
                    string.IsNullOrWhiteSpace(log.oda) ? "-" : log.oda,
                    log.sicaklik.HasValue ? $"{log.sicaklik.Value:0.0} C" : "-",
                    log.nem.HasValue ? $"{log.nem.Value:0.0} %" : "-",
                    string.IsNullOrWhiteSpace(log.mq2_durum) ? "-" : log.mq2_durum,
                    string.IsNullOrWhiteSpace(log.mq8_durum) ? "-" : log.mq8_durum
                ];

                DataGridViewRow? satir = sonSensorKayitlariTablosu.Rows
                    .Cast<DataGridViewRow>()
                    .FirstOrDefault(mevcut => mevcut.Tag is int id && id == log.id);

                if (satir == null)
                {
                    sonSensorKayitlariTablosu.Rows.Insert(index, degerler);
                    satir = sonSensorKayitlariTablosu.Rows[index];
                    satir.Tag = log.id;
                }
                else
                {
                    if (satir.Index != index)
                    {
                        sonSensorKayitlariTablosu.Rows.Remove(satir);
                        sonSensorKayitlariTablosu.Rows.Insert(index, satir);
                    }

                    for (int sutun = 0; sutun < degerler.Length; sutun++)
                    {
                        if (!Equals(satir.Cells[sutun].Value, degerler[sutun]))
                            satir.Cells[sutun].Value = degerler[sutun];
                    }
                }
            }
            sonSensorKayitlariTablosu.ResumeLayout();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Son sensor kayitlari alinamadi: " + ex.Message);
        }
    }

    private void AktifUyarilariGuncelle()
    {
        if (aktifUyarilarPaneli == null) return;
        HashSet<string> guncelAnahtarlar = [];

        foreach (SensorData sensor in sensorVerileri.Where(SensorAktifMi))
        {
            foreach (string mesaj in SensorUyariMesajlari(sensor))
            {
                string anahtar = $"{sensor.oda_adi}|{mesaj}";
                guncelAnahtarlar.Add(anahtar);
                if (!aktifUyariAnahtarlari.Contains(anahtar))
                {
                    uyariGecmisi.Add($"{DateTime.Now:dd.MM.yyyy HH:mm:ss} | {sensor.oda_adi} | {mesaj}");
                }
            }
        }

        aktifUyariAnahtarlari = guncelAnahtarlar;
        if (uyariGecmisi.Count > 100) uyariGecmisi.RemoveRange(0, uyariGecmisi.Count - 100);

        string yeniMetin = uyariGecmisi.Count == 0
            ? "Henuz uyari kaydi yok."
            : string.Join(Environment.NewLine, uyariGecmisi);
        if (aktifUyarilarLabel.Text != yeniMetin)
            aktifUyarilarLabel.Text = yeniMetin;

        FontStyle yeniStil = uyariGecmisi.Count > 0 ? FontStyle.Bold : FontStyle.Regular;
        if (aktifUyarilarLabel.Font.Style != yeniStil)
        {
            aktifUyarilarLabel.Font.Dispose();
            aktifUyarilarLabel.Font = new Font("Segoe UI", 10, yeniStil);
        }

        aktifUyarilarLabel.ForeColor = uyariGecmisi.Count == 0 ? ikincilYaziRengi : uyariRengi;
        aktifUyarilarLabel.MaximumSize = new Size(Math.Max(100, aktifUyarilarPaneli.Width - 65), 0);
    }

    private bool SensorTehlikeliMi(string? durum) => sensorAlertEvaluator.IsGasStatusDangerous(durum);
    private bool SensorUyarisiVar(SensorData? sensor) =>
        sensor?.tehlikeli ?? sensorAlertEvaluator.HasAlert(sensor, GuncelEsikAyarlari());
    private IReadOnlyList<string> SensorUyariMesajlari(SensorData? sensor) => sensorAlertEvaluator.GetAlertMessages(sensor, GuncelEsikAyarlari());
    private bool SensorAktifMi(SensorData? sensor) => sensorAlertEvaluator.IsSensorActive(sensor);

    private ThresholdSettings GuncelEsikAyarlari() => new()
    {
        sicaklik_ust_sinir = sicaklikUyariEsigi,
        nem_ust_sinir = nemUyariEsigi,
        mq2_analog_ust_sinir = mq2AnalogUyariEsigi,
        mq8_analog_ust_sinir = mq8AnalogUyariEsigi
    };
}
