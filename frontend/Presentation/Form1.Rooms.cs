using otmi_arayuz.Domain;

namespace otmi_arayuz
{
    public partial class Form1
    {
        private readonly Dictionary<int, Panel> odaKartlari = [];

        // ODALARI GÖSTER
        private void OdalariGoster()
        {
            if (odaPaneli == null)
                return;

            HashSet<int> mevcutOdaIdleri = odalar.Select(oda => oda.id).ToHashSet();

            foreach (int silinenOdaId in odaKartlari.Keys.Where(id => !mevcutOdaIdleri.Contains(id)).ToList())
            {
                Panel silinenKart = odaKartlari[silinenOdaId];

                if (silinenKart.Parent == odaPaneli)
                {
                    odaPaneli.Controls.Remove(silinenKart);
                }

                silinenKart.Dispose();
                odaKartlari.Remove(silinenOdaId);
            }

            odaPaneli.SuspendLayout();

            try
            {
                const int sutunSayisi = 4;
                const int kartlarArasiBosluk = 14;

                int kartGenisligi = Math.Max(
                    250,
                    (odaPaneli.ClientSize.Width - (sutunSayisi * kartlarArasiBosluk)) / sutunSayisi
                );

                for (int index = 0; index < odalar.Count; index++)
                {
                    Room oda = odalar[index];
                    SensorData? sensor = sensorVerileri.Find(
                            s =>
                                string.Equals(
                                    s.oda_adi,
                                    oda.oda_adi,
                                    StringComparison.OrdinalIgnoreCase
                                )
                        );

                    if (!odaKartlari.TryGetValue(oda.id, out Panel? odaKarti) || odaKarti.IsDisposed)
                    {
                        if (odaKarti?.IsDisposed == true)
                        {
                            odaKartlari.Remove(oda.id);
                        }

                        odaKarti = OdaKartiOlustur(oda, sensor, kartGenisligi, 260);
                        odaKarti.Margin = new Padding(0, 0, 14, 12);
                        odaKartlari[oda.id] = odaKarti;
                    }
                    else
                    {
                        OdaKartiniGuncelle(odaKarti, oda, sensor);
                    }

                    if (odaKarti.Parent != odaPaneli)
                    {
                        odaPaneli.Controls.Add(odaKarti);
                    }

                    odaPaneli.Controls.SetChildIndex(
                        odaKarti,
                        Math.Min(index, odaPaneli.Controls.Count - 1)
                    );
                }
            }
            finally
            {
                odaPaneli.ResumeLayout();
            }

            AltBolumYerlesiminiGuncelle();
        }

        // ODA SİL
        private async void OdaSilButonu_Click(
            object? sender,
            EventArgs e)
        {
            if (sender is not Button buton)
                return;
            if (buton.Tag == null)
                return;
            int roomId = Convert.ToInt32(
                    buton.Tag
                );
            Room? silinecekOda = odalar.Find(
                    o =>
                        o.id == roomId
                );
            if (silinecekOda == null)
            {
                MessageBox.Show(
                    "Oda bulunamadı.",
                    "Uyari",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            DialogResult sonuc = MessageBox.Show(
                    silinecekOda.oda_adi +
                    " silinsin mi?",
                    "Oda Sil",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );
            if (sonuc != DialogResult.Yes)
                return;
            bool basarili = await OdayiApidenSilAsync(
                    roomId
                );
            if (!basarili)
                return;
            await OdalariVeSensorleriBirlikteGetirAsync();
        }

        private void GecmisButonu_Click(object? sender, EventArgs e)
        {
            if (sender is not Button { Tag: Room oda })
                return;

            SensorHistoryForm gecmisFormu = new(sensorApiClient, oda);
            gecmisFormu.Show(this);
        }

        private async void DuzenleButonu_Click(object? sender, EventArgs e)
        {
            if (sender is not Button { Tag: Room oda })
                return;

            using RoomEditForm duzenlemeFormu = new(oda);
            if (duzenlemeFormu.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                await sensorApiClient.UpdateRoomAsync(
                    oda.id,
                    duzenlemeFormu.RoomName,
                    duzenlemeFormu.LocationName
                );
                await OdalariVeSensorleriBirlikteGetirAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Oda guncellenirken hata olustu.\n\n" + ex.Message,
                    "API Hatasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ODA KARTI
        private Panel OdaKartiOlustur(
            Room oda,
            SensorData? sensor,
            int genislik,
            int yukseklik)
        {
            int ikinciSutunX = (genislik / 2) + 7;
            int birinciSutunGenisligi = ikinciSutunX - 36;
            int ikinciSutunGenisligi = genislik - ikinciSutunX - 18;
            Panel kart = new Panel();
            kart.Size = new Size(genislik, yukseklik);
            kart.BackColor = kartRengi;
            kart.BorderStyle = BorderStyle.None;
            KontrolKenarlariniYumusat(
                kart,
                8
            );
            bool sensorAktif = SensorAktifMi(sensor);
            bool sicaklikTehlikeli = sensorAktif &&
                sensor != null &&
                sensor.sicaklik.HasValue &&
                sensor.sicaklik.Value >= sicaklikUyariEsigi;
            bool nemTehlikeli = sensorAktif &&
                sensor != null &&
                sensor.nem.HasValue &&
                sensor.nem.Value >= nemUyariEsigi;
            bool mq2Tehlikeli = sensorAktif &&
                (
                    SensorTehlikeliMi(sensor?.mq2_durum) ||
                    (
                        sensor != null &&
                        sensor.mq2_analog.HasValue &&
                        sensor.mq2_analog.Value >= mq2AnalogUyariEsigi
                    )
                );
            bool mq8Tehlikeli = sensorAktif &&
                (
                    SensorTehlikeliMi(sensor?.mq8_durum) ||
                    (
                        sensor != null &&
                        sensor.mq8_analog.HasValue &&
                        sensor.mq8_analog.Value >= mq8AnalogUyariEsigi
                    )
                );
            bool tehlikeliDurum = SensorUyarisiVar(sensor);
            string durumMetni = "VERI YOK";
            Color durumRengi = ikincilYaziRengi;
            if (sensor == null)
            {
                durumMetni = "VERI YOK";
            }
            else if (!sensorAktif)
            {
                durumMetni = "BAGLANTI YOK";
                durumRengi = uyariRengi;
            }
            else if (tehlikeliDurum)
            {
                durumMetni = "UYARI";
                durumRengi = uyariRengi;
            }
            else
            {
                durumMetni = "NORMAL";
                durumRengi = normalRengi;
            }
            Panel durumCizgisi = new Panel();
            durumCizgisi.Name = "durumCizgisi";
            durumCizgisi.Location = new Point(0, 0);
            durumCizgisi.Size = new Size(4, yukseklik);
            durumCizgisi.BackColor = durumRengi;
            kart.Controls.Add(durumCizgisi);
            Label baslik = new Label();
            baslik.Name = "odaBaslik";
            baslik.Text = oda.oda_adi;
            baslik.Font = new Font(
                    "Segoe UI",
                    12,
                    FontStyle.Bold
                );
            baslik.ForeColor = baslikRengi;
            baslik.Location = new Point(18, 12);
            baslik.AutoSize = false;
            baslik.Size = new Size(genislik - 150, 24);
            baslik.AutoEllipsis = true;
            odaKartToolTip.SetToolTip(baslik, oda.oda_adi);
            kart.Controls.Add(baslik);
            Label durumRozeti = new Label();
            durumRozeti.Name = "durumRozeti";
            durumRozeti.Text = durumMetni;
            durumRozeti.Font = new Font(
                    "Segoe UI",
                    8,
                    FontStyle.Bold
                );
            durumRozeti.ForeColor = Color.FromArgb(8, 13, 18);
            durumRozeti.BackColor = durumRengi;
            durumRozeti.TextAlign = ContentAlignment.MiddleCenter;
            durumRozeti.Location = new Point(genislik - 122, 12);
            durumRozeti.Size = new Size(104, 22);
            kart.Controls.Add(durumRozeti);
            Label konum = new Label();
            konum.Name = "odaKonum";
            konum.Text = string.IsNullOrWhiteSpace(oda.konum)
                    ? "Konum belirtilmedi"
                    : oda.konum;
            konum.Font = new Font(
                    "Segoe UI",
                    8
                );
            konum.ForeColor = ikincilYaziRengi;
            konum.Location = new Point(18, 38);
            konum.Size = new Size(genislik - 36, 18);
            konum.AutoEllipsis = true;
            odaKartToolTip.SetToolTip(konum, konum.Text);
            kart.Controls.Add(konum);
            Panel ayirici = new Panel();
            ayirici.BackColor = Color.FromArgb(42, 52, 65);
            ayirici.Location = new Point(18, 61);
            ayirici.Size = new Size(genislik - 36, 1);
            kart.Controls.Add(ayirici);
            Label sicaklikBaslik = new Label();
            sicaklikBaslik.Text = "Sicaklik";
            sicaklikBaslik.ForeColor = ikincilYaziRengi;
            sicaklikBaslik.Location = new Point(18, 71);
            sicaklikBaslik.Size = new Size(birinciSutunGenisligi, 18);
            kart.Controls.Add(sicaklikBaslik);
            Label sicaklik = new Label();
            sicaklik.Name = "sicaklikDegeri";
            sicaklik.Text = sensor != null && sensor.sicaklik.HasValue
                    ? sensor.sicaklik.Value.ToString("0.0") + " C"
                    : "Veri yok";
            sicaklik.Font = new Font(
                    "Segoe UI",
                    12,
                    FontStyle.Bold
                );
            sicaklik.ForeColor = sicaklikTehlikeli
                    ? uyariRengi
                    : baslikRengi;
            sicaklik.Location = new Point(18, 89);
            sicaklik.Size = new Size(birinciSutunGenisligi, 28);
            sicaklik.TextAlign = ContentAlignment.MiddleLeft;
            kart.Controls.Add(sicaklik);
            Label nemBaslik = new Label();
            nemBaslik.Text = "Nem";
            nemBaslik.ForeColor = ikincilYaziRengi;
            nemBaslik.Location = new Point(ikinciSutunX, 71);
            nemBaslik.Size = new Size(ikinciSutunGenisligi, 18);
            kart.Controls.Add(nemBaslik);
            Label nem = new Label();
            nem.Name = "nemDegeri";
            nem.Text = sensor != null && sensor.nem.HasValue
                    ? sensor.nem.Value.ToString("0.0") + " %"
                    : "Veri yok";
            nem.Font = new Font(
                    "Segoe UI",
                    12,
                    FontStyle.Bold
                );
            nem.ForeColor = nemTehlikeli
                    ? uyariRengi
                    : baslikRengi;
            nem.Location = new Point(ikinciSutunX, 89);
            nem.Size = new Size(ikinciSutunGenisligi, 28);
            nem.TextAlign = ContentAlignment.MiddleLeft;
            kart.Controls.Add(nem);
            Label mq2Baslik = new Label();
            mq2Baslik.Text = "MQ2";
            mq2Baslik.ForeColor = ikincilYaziRengi;
            mq2Baslik.Location = new Point(18, 126);
            mq2Baslik.Size = new Size(birinciSutunGenisligi, 18);
            kart.Controls.Add(mq2Baslik);
            Label mq2 = new Label();
            mq2.Name = "mq2Degeri";
            if (sensor == null ||
                (!sensor.mq2_analog.HasValue &&
                 string.IsNullOrWhiteSpace(sensor.mq2_durum)))
            {
                mq2.Text = "VERI YOK";
                mq2.ForeColor = ikincilYaziRengi;
            }
            else
            {
                string mq2Durum = string.IsNullOrWhiteSpace(sensor.mq2_durum)
                    ? "DURUM YOK"
                    : sensor.mq2_durum;
                string mq2Analog = sensor.mq2_analog?.ToString() ?? "-";
                mq2.Text = $"{mq2Durum} ({mq2Analog})";
                mq2.ForeColor = mq2Tehlikeli
                        ? uyariRengi
                        : normalRengi;
            }
            mq2.Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold
                );
            mq2.Location = new Point(18, 146);
            mq2.Size = new Size(birinciSutunGenisligi, 24);
            mq2.AutoEllipsis = true;
            kart.Controls.Add(mq2);
            Label mq8Baslik = new Label();
            mq8Baslik.Text = "MQ8";
            mq8Baslik.ForeColor = ikincilYaziRengi;
            mq8Baslik.Location = new Point(ikinciSutunX, 126);
            mq8Baslik.Size = new Size(ikinciSutunGenisligi, 18);
            kart.Controls.Add(mq8Baslik);
            Label mq8 = new Label();
            mq8.Name = "mq8Degeri";
            if (sensor == null ||
                (!sensor.mq8_analog.HasValue &&
                 string.IsNullOrWhiteSpace(sensor.mq8_durum)))
            {
                mq8.Text = "VERI YOK";
                mq8.ForeColor = ikincilYaziRengi;
            }
            else
            {
                string mq8Durum = string.IsNullOrWhiteSpace(sensor.mq8_durum)
                    ? "DURUM YOK"
                    : sensor.mq8_durum;
                string mq8Analog = sensor.mq8_analog?.ToString() ?? "-";
                mq8.Text = $"{mq8Durum} ({mq8Analog})";
                mq8.ForeColor = mq8Tehlikeli
                        ? uyariRengi
                        : normalRengi;
            }
            mq8.Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold
                );
            mq8.Location = new Point(ikinciSutunX, 146);
            mq8.Size = new Size(ikinciSutunGenisligi, 24);
            mq8.AutoEllipsis = true;
            kart.Controls.Add(mq8);

            Panel veriAyirici = new Panel();
            veriAyirici.BackColor = Color.FromArgb(42, 52, 65);
            veriAyirici.Location = new Point(18, 177);
            veriAyirici.Size = new Size(genislik - 36, 1);
            kart.Controls.Add(veriAyirici);

            DateTime? sonVeriZamani = sensor?.son_veri_zamani ?? sensor?.timestamp;
            Label sonVeriLabel = new Label();
            sonVeriLabel.Name = "sonVeri";
            sonVeriLabel.Text = "Son veri: " +
                (sonVeriZamani.HasValue
                    ? sonVeriZamani.Value.ToString("dd.MM.yyyy HH:mm:ss")
                    : "-");
            sonVeriLabel.Font = new Font("Segoe UI", 8);
            sonVeriLabel.ForeColor = ikincilYaziRengi;
            sonVeriLabel.Location = new Point(18, 184);
            sonVeriLabel.Size = new Size(genislik - 36, 18);
            sonVeriLabel.AutoEllipsis = true;
            kart.Controls.Add(sonVeriLabel);

            double? veriYasi = sensor?.live_age_seconds ?? sensor?.sensor_age_seconds;
            string baglanti = sensor == null
                ? "VERI YOK"
                : !string.IsNullOrWhiteSpace(sensor.baglanti_durumu)
                    ? sensor.baglanti_durumu.Replace('_', ' ')
                    : sensorAktif ? "BAGLI" : "BAGLANTI YOK";
            string guncellik = sensor?.veri_guncel switch
            {
                true => "GUNCEL",
                false => "GUNCEL DEGIL",
                null => "-"
            };
            string yasMetni = veriYasi.HasValue
                ? $"{Math.Max(0, (int)Math.Round(veriYasi.Value))} sn once"
                : "-";

            Label baglantiDetayLabel = new Label();
            baglantiDetayLabel.Name = "baglantiDetayi";
            baglantiDetayLabel.Text = $"{baglanti}  |  {guncellik}  |  {yasMetni}";
            baglantiDetayLabel.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            baglantiDetayLabel.ForeColor = sensorAktif ? normalRengi : uyariRengi;
            baglantiDetayLabel.Location = new Point(18, 203);
            baglantiDetayLabel.Size = new Size(genislik - 36, 18);
            baglantiDetayLabel.AutoEllipsis = true;
            kart.Controls.Add(baglantiDetayLabel);

            Button gecmisButonu = new Button();
            gecmisButonu.Name = "gecmisButonu";
            gecmisButonu.Text = "GECMIS";
            gecmisButonu.Font = new Font(
                    "Segoe UI",
                    8,
                    FontStyle.Bold
                );
            gecmisButonu.Size = new Size(70, 24);
            gecmisButonu.Location = new Point(genislik - 222, yukseklik - 36);
            gecmisButonu.Tag = oda;
            ButonStiliniUygula(
                gecmisButonu,
                Color.FromArgb(30, 64, 85),
                Color.White
            );
            gecmisButonu.Click += GecmisButonu_Click;
            kart.Controls.Add(gecmisButonu);
            Button duzenleButonu = new Button();
            duzenleButonu.Name = "duzenleButonu";
            duzenleButonu.Text = "DUZENLE";
            duzenleButonu.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            duzenleButonu.Size = new Size(70, 24);
            duzenleButonu.Location = new Point(genislik - 144, yukseklik - 36);
            duzenleButonu.Tag = oda;
            ButonStiliniUygula(
                duzenleButonu,
                Color.FromArgb(71, 85, 105),
                Color.White
            );
            duzenleButonu.Click += DuzenleButonu_Click;
            kart.Controls.Add(duzenleButonu);
            Button silButonu = new Button();
            silButonu.Text = "SIL";
            silButonu.Font = new Font(
                    "Segoe UI",
                    8,
                    FontStyle.Bold
                );
            silButonu.Size = new Size(48, 24);
            silButonu.Location = new Point(genislik - 66, yukseklik - 36);
            silButonu.Tag = oda.id;
            ButonStiliniUygula(
                silButonu,
                Color.FromArgb(127, 29, 29),
                Color.White
            );
            silButonu.Click += OdaSilButonu_Click;
            kart.Controls.Add(silButonu);
            return kart;
        }

        private void OdaKartiniGuncelle(Panel kart, Room oda, SensorData? sensor)
        {
            bool sensorAktif = SensorAktifMi(sensor);
            bool tehlikeli = SensorUyarisiVar(sensor);
            Color durumRengi = sensor == null
                ? ikincilYaziRengi
                : !sensorAktif || tehlikeli ? uyariRengi : normalRengi;
            string durumMetni = sensor == null
                ? "VERI YOK"
                : !sensorAktif ? "BAGLANTI YOK" : tehlikeli ? "UYARI" : "NORMAL";

            KontroluGuncelle<Panel>(kart, "durumCizgisi", kontrol => kontrol.BackColor = durumRengi);
            KontroluGuncelle<Label>(kart, "odaBaslik", kontrol => kontrol.Text = oda.oda_adi);
            KontroluGuncelle<Label>(kart, "odaKonum", kontrol =>
                kontrol.Text = string.IsNullOrWhiteSpace(oda.konum) ? "Konum belirtilmedi" : oda.konum);
            KontroluGuncelle<Label>(kart, "durumRozeti", kontrol =>
            {
                kontrol.Text = durumMetni;
                kontrol.BackColor = durumRengi;
            });

            bool sicaklikTehlikeli = sensorAktif && sensor?.sicaklik >= sicaklikUyariEsigi;
            KontroluGuncelle<Label>(kart, "sicaklikDegeri", kontrol =>
            {
                kontrol.Text = sensor?.sicaklik is double deger ? $"{deger:0.0} C" : "Veri yok";
                kontrol.ForeColor = sicaklikTehlikeli ? uyariRengi : baslikRengi;
            });

            bool nemTehlikeli = sensorAktif && sensor?.nem >= nemUyariEsigi;
            KontroluGuncelle<Label>(kart, "nemDegeri", kontrol =>
            {
                kontrol.Text = sensor?.nem is double deger ? $"{deger:0.0} %" : "Veri yok";
                kontrol.ForeColor = nemTehlikeli ? uyariRengi : baslikRengi;
            });

            GazDegeriniGuncelle(kart, "mq2Degeri", sensor?.mq2_durum, sensor?.mq2_analog,
                sensorAktif && (SensorTehlikeliMi(sensor?.mq2_durum) || sensor?.mq2_analog >= mq2AnalogUyariEsigi));
            GazDegeriniGuncelle(kart, "mq8Degeri", sensor?.mq8_durum, sensor?.mq8_analog,
                sensorAktif && (SensorTehlikeliMi(sensor?.mq8_durum) || sensor?.mq8_analog >= mq8AnalogUyariEsigi));

            DateTime? sonVeri = sensor?.son_veri_zamani ?? sensor?.timestamp;
            KontroluGuncelle<Label>(kart, "sonVeri", kontrol =>
                kontrol.Text = "Son veri: " + (sonVeri?.ToString("dd.MM.yyyy HH:mm:ss") ?? "-"));

            double? veriYasi = sensor?.live_age_seconds ?? sensor?.sensor_age_seconds;
            string baglanti = sensor == null
                ? "VERI YOK"
                : !string.IsNullOrWhiteSpace(sensor.baglanti_durumu)
                    ? sensor.baglanti_durumu.Replace('_', ' ')
                    : sensorAktif ? "BAGLI" : "BAGLANTI YOK";
            string guncellik = sensor?.veri_guncel switch
            {
                true => "GUNCEL",
                false => "GUNCEL DEGIL",
                null => "-"
            };
            string yas = veriYasi.HasValue
                ? $"{Math.Max(0, (int)Math.Round(veriYasi.Value))} sn once"
                : "-";
            KontroluGuncelle<Label>(kart, "baglantiDetayi", kontrol =>
            {
                kontrol.Text = $"{baglanti}  |  {guncellik}  |  {yas}";
                kontrol.ForeColor = sensorAktif ? normalRengi : uyariRengi;
            });

            KontroluGuncelle<Button>(kart, "gecmisButonu", kontrol => kontrol.Tag = oda);
            KontroluGuncelle<Button>(kart, "duzenleButonu", kontrol => kontrol.Tag = oda);
            KontroluGuncelle<Label>(kart, "odaBaslik", kontrol => odaKartToolTip.SetToolTip(kontrol, oda.oda_adi));
            KontroluGuncelle<Label>(kart, "odaKonum", kontrol => odaKartToolTip.SetToolTip(kontrol, kontrol.Text));
        }

        private void GazDegeriniGuncelle(
            Panel kart,
            string kontrolAdi,
            string? durum,
            int? analog,
            bool tehlikeli)
        {
            KontroluGuncelle<Label>(kart, kontrolAdi, kontrol =>
            {
                if (!analog.HasValue && string.IsNullOrWhiteSpace(durum))
                {
                    kontrol.Text = "VERI YOK";
                    kontrol.ForeColor = ikincilYaziRengi;
                    return;
                }

                kontrol.Text = $"{(string.IsNullOrWhiteSpace(durum) ? "DURUM YOK" : durum)} ({analog?.ToString() ?? "-"})";
                kontrol.ForeColor = tehlikeli ? uyariRengi : normalRengi;
            });
        }

        private static void KontroluGuncelle<T>(Panel kart, string ad, Action<T> guncelle)
            where T : Control
        {
            if (kart.Controls.Find(ad, true).FirstOrDefault() is T kontrol)
                guncelle(kontrol);
        }
    }
}
