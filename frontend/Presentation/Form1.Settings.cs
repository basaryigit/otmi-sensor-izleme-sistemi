using otmi_arayuz.Domain;

namespace otmi_arayuz
{
    public partial class Form1
    {
        // ESIK AYARLARI API
        private async Task EsikAyarlariniGetirAsync()
        {
            try
            {
                ThresholdSettings? settings = await sensorApiClient.GetThresholdSettingsAsync();
                if (settings == null)
                {
                    return;
                }
                EsikAyarlariniUygula(settings);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Esik ayarlari alinamadi: " +
                    ex.Message
                );
            }
        }

        private async Task<bool> EsikAyarlariniKaydetAsync(
            ThresholdSettings settings)
        {
            try
            {
                ThresholdSettings? sonuc = await sensorApiClient.SaveThresholdSettingsAsync(settings);
                if (sonuc != null)
                {
                    EsikAyarlariniUygula(sonuc);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Esik ayarlari kaydedilirken hata olustu.\n\n" +
                    ex.Message,
                    "API Hatasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
        }

        private void EsikAyarlariniUygula(
            ThresholdSettings settings)
        {
            sicaklikUyariEsigi = settings.sicaklik_ust_sinir;
            nemUyariEsigi = settings.nem_ust_sinir;
            mq2AnalogUyariEsigi = settings.mq2_analog_ust_sinir;
            mq8AnalogUyariEsigi = settings.mq8_analog_ust_sinir;
        }

        // API ÜZERİNDEN ODA EKLE
        private async Task<bool> OdayiApiyeEkleAsync(
            string odaAdi,
            string konum)
        {
            try
            {
                await sensorApiClient.AddRoomAsync(odaAdi, konum);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Oda eklenirken hata oluştu.\n\n" +
                    ex.Message,
                    "API Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
        }

        // API ÜZERİNDEN ODA SİL
        private async Task<bool> OdayiApidenSilAsync(
            int roomId)
        {
            try
            {
                await sensorApiClient.DeleteRoomAsync(roomId);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Oda silinirken hata oluştu.\n\n" +
                    ex.Message,
                    "API Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
        }

        // AYARLAR
        private void AyarlarButonu_Click(
            object? sender,
            EventArgs e)
        {
            using (Form ayarlarForm = new Form())
            {
                ayarlarForm.Text = "Ayarlar";
                ayarlarForm.Size = new Size(820, 470);
                ayarlarForm.StartPosition = FormStartPosition.CenterParent;
                ayarlarForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                ayarlarForm.MaximizeBox = false;
                ayarlarForm.MinimizeBox = false;
                ayarlarForm.BackColor = arkaPlan;
                Label baslik = new Label();
                baslik.Text = "AYARLAR";
                baslik.Font = new Font(
                        "Segoe UI",
                        18,
                        FontStyle.Bold
                    );
                baslik.Location = new Point(25, 20);
                baslik.AutoSize = true;
                baslik.ForeColor = baslikRengi;
                ayarlarForm.Controls.Add(
                    baslik);
                Label aciklama = new Label();
                aciklama.Text = "Oda kayitlari ve alarm esikleri";
                aciklama.Font = new Font(
                        "Segoe UI",
                        9
                    );
                aciklama.ForeColor = ikincilYaziRengi;
                aciklama.Location = new Point(27, 55);
                aciklama.AutoSize = true;
                ayarlarForm.Controls.Add(
                    aciklama);
                Panel odaPanel = AyarPaneliOlustur(
                        "YENI ODA",
                        25,
                        95,
                        360,
                        260
                    );
                ayarlarForm.Controls.Add(
                    odaPanel);
                Panel esikPanel = AyarPaneliOlustur(
                        "UYARI ESIKLERI",
                        405,
                        95,
                        370,
                        260
                    );
                ayarlarForm.Controls.Add(
                    esikPanel);
                Label odaBaslik = new Label();
                odaBaslik.Text = "Oda Adi";
                odaBaslik.Font = new Font(
                        "Segoe UI",
                        9
                    );
                odaBaslik.Location = new Point(20, 60);
                odaBaslik.AutoSize = true;
                odaBaslik.ForeColor = ikincilYaziRengi;
                odaPanel.Controls.Add(
                    odaBaslik);
                TextBox odaAdiTextBox = MetinKutusuOlustur();
                odaAdiTextBox.Location = new Point(20, 85);
                odaAdiTextBox.Size = new Size(315, 30);
                odaPanel.Controls.Add(
                    odaAdiTextBox);
                Label konumLabel = new Label();
                konumLabel.Text = "Konum";
                konumLabel.Location = new Point(20, 125);
                konumLabel.AutoSize = true;
                konumLabel.ForeColor = ikincilYaziRengi;
                odaPanel.Controls.Add(
                    konumLabel);
                TextBox konumTextBox = MetinKutusuOlustur();
                konumTextBox.Location = new Point(20, 150);
                konumTextBox.Size = new Size(315, 30);
                odaPanel.Controls.Add(
                    konumTextBox);
                Button odaEkleButonu = new Button();
                odaEkleButonu.Text = "ODA EKLE";
                odaEkleButonu.Size = new Size(130, 34);
                odaEkleButonu.Location = new Point(205, 205);
                ButonStiliniUygula(
                    odaEkleButonu,
                    vurguRengi,
                    Color.FromArgb(8, 13, 18)
                );
                odaEkleButonu.Click += async (odaSender, odaEvent) =>
                {
                    string yeniOda = odaAdiTextBox.Text.Trim();
                    if (string.IsNullOrWhiteSpace(yeniOda))
                    {
                        MessageBox.Show(
                            "Oda adi bos birakilamaz.",
                            "Uyari",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }
                    bool basarili = await OdayiApiyeEkleAsync(
                            yeniOda,
                            konumTextBox.Text.Trim()
                        );
                    if (!basarili)
                        return;
                    odaAdiTextBox.Clear();
                    konumTextBox.Clear();
                    await OdalariVeSensorleriBirlikteGetirAsync();
                };
                odaPanel.Controls.Add(
                    odaEkleButonu);
                Label esikBaslik = new Label();
                esikBaslik.Text = "Degerleri klavyeden girin";
                esikBaslik.Font = new Font(
                        "Segoe UI",
                        9
                    );
                esikBaslik.Location = new Point(20, 60);
                esikBaslik.AutoSize = true;
                esikBaslik.ForeColor = ikincilYaziRengi;
                esikPanel.Controls.Add(
                    esikBaslik);
                TextBox sicaklikEsik = EsikKutusuOlustur(
                        esikPanel,
                        "Sicaklik ust sinir (C)",
                        sicaklikUyariEsigi,
                        20,
                        95
                    );
                TextBox nemEsik = EsikKutusuOlustur(
                        esikPanel,
                        "Nem ust sinir (%)",
                        nemUyariEsigi,
                        20,
                        132
                    );
                TextBox mq2Esik = EsikKutusuOlustur(
                        esikPanel,
                        "MQ2 analog ust sinir",
                        mq2AnalogUyariEsigi,
                        20,
                        169
                    );
                TextBox mq8Esik = EsikKutusuOlustur(
                        esikPanel,
                        "MQ8 analog ust sinir",
                        mq8AnalogUyariEsigi,
                        20,
                        206
                    );
                Button kaydetButonu = new Button();
                kaydetButonu.Text = "KAYDET";
                kaydetButonu.Size = new Size(120, 36);
                kaydetButonu.Location = new Point(655, 375);
                ButonStiliniUygula(
                    kaydetButonu,
                    normalRengi,
                    Color.FromArgb(8, 13, 18)
                );
                kaydetButonu.Click += async (kaydetSender, kaydetEvent) =>
                {
                    if (!double.TryParse(sicaklikEsik.Text, out double sicaklikDegeri) ||
                        sicaklikDegeri < 0 ||
                        sicaklikDegeri > 150)
                    {
                        MessageBox.Show(
                            "Sicaklik esigi 0 ile 150 arasinda sayisal bir deger olmali.",
                            "Uyari",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }
                    if (!double.TryParse(nemEsik.Text, out double nemDegeri) ||
                        nemDegeri < 0 ||
                        nemDegeri > 100)
                    {
                        MessageBox.Show(
                            "Nem esigi 0 ile 100 arasinda sayisal bir deger olmali.",
                            "Uyari",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }
                    if (!int.TryParse(mq2Esik.Text, out int mq2Degeri) ||
                        mq2Degeri < 0 ||
                        mq2Degeri > 4095)
                    {
                        MessageBox.Show(
                            "MQ2 analog esigi 0 ile 4095 arasinda tam sayi olmali.",
                            "Uyari",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }
                    if (!int.TryParse(mq8Esik.Text, out int mq8Degeri) ||
                        mq8Degeri < 0 ||
                        mq8Degeri > 4095)
                    {
                        MessageBox.Show(
                            "MQ8 analog esigi 0 ile 4095 arasinda tam sayi olmali.",
                            "Uyari",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }
                    ThresholdSettings settings = new ThresholdSettings
                    {
                        sicaklik_ust_sinir = sicaklikDegeri,
                        nem_ust_sinir = nemDegeri,
                        mq2_analog_ust_sinir = mq2Degeri,
                        mq8_analog_ust_sinir = mq8Degeri
                    };
                    bool kaydedildi = await EsikAyarlariniKaydetAsync(
                            settings
                        );
                    if (!kaydedildi)
                        return;
                    OdalariGoster();
                    SistemDurumunuGuncelle();
                    AktifUyarilariGuncelle();
                    ayarlarForm.Close();
                };
                ayarlarForm.Controls.Add(
                    kaydetButonu);
                Button iptalButonu = new Button();
                iptalButonu.Text = "IPTAL";
                iptalButonu.Size = new Size(120, 36);
                iptalButonu.Location = new Point(525, 375);
                ButonStiliniUygula(
                    iptalButonu,
                    Color.FromArgb(51, 65, 85),
                    baslikRengi
                );
                iptalButonu.Click += (iptalSender, iptalEvent) =>
                {
                    ayarlarForm.Close();
                };
                ayarlarForm.Controls.Add(
                    iptalButonu);
                ayarlarForm.ShowDialog(this);
            }
        }

        private Panel AyarPaneliOlustur(
            string baslik,
            int x,
            int y,
            int genislik,
            int yukseklik)
        {
            Panel panel = new Panel();
            panel.Location = new Point(x, y);
            panel.Size = new Size(genislik, yukseklik);
            panel.BackColor = kartRengi;
            panel.BorderStyle = BorderStyle.FixedSingle;
            Label baslikLabel = new Label();
            baslikLabel.Text = baslik;
            baslikLabel.Font = new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold
                );
            baslikLabel.ForeColor = baslikRengi;
            baslikLabel.Location = new Point(18, 18);
            baslikLabel.AutoSize = true;
            panel.Controls.Add(
                baslikLabel);
            Panel cizgi = new Panel();
            cizgi.BackColor = vurguRengi;
            cizgi.Location = new Point(20, 46);
            cizgi.Size = new Size(65, 2);
            panel.Controls.Add(
                cizgi);
            return panel;
        }

        private TextBox MetinKutusuOlustur()
        {
            TextBox kutu = new TextBox();
            kutu.BackColor = Color.FromArgb(15, 23, 32);
            kutu.ForeColor = baslikRengi;
            kutu.BorderStyle = BorderStyle.FixedSingle;
            kutu.Font = new Font(
                    "Segoe UI",
                    10
                );
            return kutu;
        }

        private TextBox EsikKutusuOlustur(
            Control form,
            string labelText,
            double value,
            int x,
            int y)
        {
            Label label = new Label();
            label.Text = labelText;
            label.Location = new Point(x, y + 5);
            label.Size = new Size(205, 24);
            label.ForeColor = ikincilYaziRengi;
            form.Controls.Add(
                label);
            TextBox kutu = MetinKutusuOlustur();
            kutu.Location = new Point(x + 215, y);
            kutu.Size = new Size(115, 30);
            kutu.Text = value % 1 == 0
                    ? value.ToString("0")
                    : value.ToString("0.0");
            form.Controls.Add(
                kutu);
            return kutu;
        }
    }
}
