using System.Drawing.Drawing2D;

namespace otmi_arayuz
{
    public partial class Form1
    {
        private void ButonStiliniUygula(
            Button buton,
            Color arkaRenk,
            Color yaziRengi)
        {
            buton.BackColor = arkaRenk;
            buton.ForeColor = yaziRengi;
            buton.FlatStyle = FlatStyle.Flat;
            buton.FlatAppearance.BorderSize = 0;
            buton.Cursor = Cursors.Hand;
        }

        private void KontrolKenarlariniYumusat(
            Control kontrol,
            int yaricap)
        {
            if (kontrol.Width <= 0 ||
                kontrol.Height <= 0)
            {
                return;
            }
            if (yaricap <= 0)
            {
                kontrol.Region = null;
                return;
            }
            int cap = yaricap * 2;
            Rectangle alan = new Rectangle(
                    0,
                    0,
                    kontrol.Width,
                    kontrol.Height
                );
            using (GraphicsPath yol = new GraphicsPath())
            {
                yol.AddArc(
                    alan.Left,
                    alan.Top,
                    cap,
                    cap,
                    180,
                    90
                );
                yol.AddArc(
                    alan.Right - cap - 1,
                    alan.Top,
                    cap,
                    cap,
                    270,
                    90
                );
                yol.AddArc(
                    alan.Right - cap - 1,
                    alan.Bottom - cap - 1,
                    cap,
                    cap,
                    0,
                    90
                );
                yol.AddArc(
                    alan.Left,
                    alan.Bottom - cap - 1,
                    cap,
                    cap,
                    90,
                    90
                );
                yol.CloseFigure();
                kontrol.Region = new Region(yol);
            }
        }

        private void TabloStiliniUygula(
            DataGridView tablo)
        {
            tablo.EnableHeadersVisualStyles = false;
            tablo.BackgroundColor = kartRengi;
            tablo.GridColor = kenarRengi;
            tablo.BorderStyle = BorderStyle.None;
            tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tablo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            tablo.ColumnHeadersHeight = 30;
            tablo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tablo.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 23, 32);
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = baslikRengi;
            tablo.ColumnHeadersDefaultCellStyle.Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold
                );
            tablo.DefaultCellStyle.BackColor = Color.FromArgb(24, 31, 40);
            tablo.DefaultCellStyle.ForeColor = baslikRengi;
            tablo.DefaultCellStyle.SelectionBackColor = Color.FromArgb(8, 145, 178);
            tablo.DefaultCellStyle.SelectionForeColor = Color.White;
            tablo.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            tablo.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(19, 26, 35);
            tablo.RowTemplate.Height = 28;
            tablo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        }

        private void AltBolumYerlesiminiGuncelle()
        {
            if (sonSensorKayitlariTablosu == null ||
                aktifUyarilarPaneli == null ||
                sonSensorKayitlariBaslikLabel == null ||
                uyariKayitlariBaslikLabel == null)
            {
                return;
            }
            const int disBosluk = 24;
            const int ortaBosluk = 14;
            const int altBosluk = 24;
            const int odaPanelY = 118;
            const int kartSatiriYuksekligi = 272;
            int satirSayisi = Math.Max(1, (odalar.Count + 3) / 4);
            int odaPanelYuksekligi = satirSayisi * kartSatiriYuksekligi;
            int sistemPanelY = odaPanelY + odaPanelYuksekligi + 14;
            int altBaslikY = sistemPanelY + 94;
            int altIcerikY = altBaslikY + 30;
            int kullanilabilirGenislik = Math.Max(200, this.ClientSize.Width - (disBosluk * 2));
            int solGenislik = (kullanilabilirGenislik - ortaBosluk) / 2;
            int sagGenislik = kullanilabilirGenislik - ortaBosluk - solGenislik;
            int sagX = disBosluk + solGenislik + ortaBosluk;
            int icerikYukseklik = Math.Max(
                    80,
                    this.ClientSize.Height - altIcerikY - altBosluk
                );
            sonSensorKayitlariBaslikLabel.Location = new Point(disBosluk + 2, altBaslikY);
            uyariKayitlariBaslikLabel.Location = new Point(sagX + 2, altBaslikY);
            sonSensorKayitlariTablosu.Location = new Point(disBosluk, altIcerikY);
            sonSensorKayitlariTablosu.Size = new Size(solGenislik, icerikYukseklik);
            aktifUyarilarPaneli.Location = new Point(sagX, altIcerikY);
            aktifUyarilarPaneli.Size = new Size(sagGenislik, icerikYukseklik);
            if (sistemPanel != null)
            {
                sistemPanel.Location = new Point(disBosluk, sistemPanelY);
                sistemPanel.Size = new Size(kullanilabilirGenislik, 76);
                KontrolKenarlariniYumusat(
                    sistemPanel,
                    8
                );
            }
            if (odaPaneli != null)
            {
                odaPaneli.Location = new Point(disBosluk, odaPanelY);
                odaPaneli.Size = new Size(kullanilabilirGenislik, odaPanelYuksekligi);
            }
            AktifUyarilariGuncelle();
        }

        // ANA ARAYÜZ
        private void ArayuzuOlustur()
        {
            const int disBosluk = 24;
            const int kartPanelY = 118;
            const int kartPanelYukseklik = 272;
            const int sistemPanelY = 404;
            const int altBolumBaslikY = 498;
            const int altBolumY = 528;
            const int altBosluk = 24;
            const int ortaBosluk = 14;
            Panel anaPanel = new Panel();
            anaPanel.Dock = DockStyle.Fill;
            anaPanel.BackColor = arkaPlan;
            anaPanel.AutoScroll = false;
            this.Controls.Add(anaPanel);

            // ÜST BAŞLIK
            Label baslik = new Label();
            baslik.Text = "SENSOR IZLEME SISTEMI";
            baslik.Font = new Font(
                    "Segoe UI",
                    21,
                    FontStyle.Bold
                );
            baslik.ForeColor = baslikRengi;
            baslik.AutoSize = true;
            baslik.Location = new Point(disBosluk, 20);
            anaPanel.Controls.Add(baslik);
            Label altBaslik = new Label();
            altBaslik.Text = "Endustriyel ortam izleme ve alarm paneli";
            altBaslik.Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Regular
                );
            altBaslik.ForeColor = ikincilYaziRengi;
            altBaslik.AutoSize = true;
            altBaslik.Location = new Point(disBosluk + 2, 60);
            anaPanel.Controls.Add(altBaslik);
            apiDurumLabel = new Label();
            apiDurumLabel.Text = "API BAGLANTISI KONTROL EDILIYOR";
            apiDurumLabel.Font = new Font(
                    "Segoe UI",
                    8,
                    FontStyle.Bold
                );
            apiDurumLabel.ForeColor = ikincilYaziRengi;
            apiDurumLabel.AutoSize = true;
            apiDurumLabel.Location = new Point(disBosluk + 2, 85);
            anaPanel.Controls.Add(apiDurumLabel);
            Button ayarlarButonu = new Button();
            ayarlarButonu.Text = "AYARLAR";
            ayarlarButonu.Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold
                );
            ayarlarButonu.Size = new Size(118, 36);
            ayarlarButonu.Anchor = AnchorStyles.Top |
                AnchorStyles.Right;
            ayarlarButonu.Location = new Point(anaPanel.ClientSize.Width - disBosluk - 118, 22);
            ButonStiliniUygula(
                ayarlarButonu,
                vurguRengi,
                Color.FromArgb(8, 13, 18)
            );
            ayarlarButonu.Click += AyarlarButonu_Click;
            anaPanel.Controls.Add(ayarlarButonu);

            // ODA KARTLARI
            odaPaneli = new DoubleBufferedFlowLayoutPanel();
            odaPaneli.Location = new Point(disBosluk, kartPanelY);
            odaPaneli.Size = new Size(anaPanel.ClientSize.Width - (disBosluk * 2), kartPanelYukseklik);
            odaPaneli.Anchor = AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;
            odaPaneli.BackColor = arkaPlan;
            odaPaneli.AutoScroll = false;
            odaPaneli.WrapContents = true;
            odaPaneli.FlowDirection = FlowDirection.LeftToRight;
            odaPaneli.Padding = new Padding(0);
            anaPanel.Controls.Add(odaPaneli);

            // SISTEM DURUMU - TEK SATIR
            sistemPanel = new Panel();
            sistemPanel.BackColor = kartRengi;
            sistemPanel.Location = new Point(disBosluk, sistemPanelY);
            sistemPanel.Size = new Size(anaPanel.ClientSize.Width - (disBosluk * 2), 76);
            sistemPanel.Anchor = AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;
            sistemPanel.BorderStyle = BorderStyle.None;
            KontrolKenarlariniYumusat(
                sistemPanel,
                8
            );
            anaPanel.Controls.Add(sistemPanel);
            Label sistemBaslik = new Label();
            sistemBaslik.Text = "SISTEM DURUMU";
            sistemBaslik.Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold
                );
            sistemBaslik.ForeColor = ikincilYaziRengi;
            sistemBaslik.AutoSize = false;
            sistemBaslik.Location = new Point(20, 0);
            sistemBaslik.Size = new Size(150, 76);
            sistemBaslik.TextAlign = ContentAlignment.MiddleLeft;
            sistemPanel.Controls.Add(sistemBaslik);
            sistemDurumuLabel = new Label();
            sistemDurumuLabel.Text = "KONTROL EDILIYOR";
            sistemDurumuLabel.Font = new Font(
                    "Segoe UI",
                    13,
                    FontStyle.Bold
                );
            sistemDurumuLabel.ForeColor = ikincilYaziRengi;
            sistemDurumuLabel.AutoSize = false;
            sistemDurumuLabel.Location = new Point(168, 7);
            sistemDurumuLabel.Size = new Size(360, 32);
            sistemDurumuLabel.TextAlign = ContentAlignment.MiddleLeft;
            sistemDurumuLabel.AutoEllipsis = true;
            sistemPanel.Controls.Add(sistemDurumuLabel);
            sistemNedeniLabel = new Label();
            sistemNedeniLabel.Text = "Sistem verileri kontrol ediliyor.";
            sistemNedeniLabel.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            sistemNedeniLabel.ForeColor = ikincilYaziRengi;
            sistemNedeniLabel.AutoSize = false;
            sistemNedeniLabel.Location = new Point(168, 39);
            sistemNedeniLabel.Size = new Size(anaPanel.ClientSize.Width - 220, 26);
            sistemNedeniLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sistemNedeniLabel.TextAlign = ContentAlignment.MiddleLeft;
            sistemNedeniLabel.AutoEllipsis = true;
            sistemPanel.Controls.Add(sistemNedeniLabel);

            // ALT BÖLÜMLER
            int kullanilabilirGenislik = Math.Max(
                    200,
                    anaPanel.ClientSize.Width - (disBosluk * 2)
                );
            int solGenislik = (kullanilabilirGenislik - ortaBosluk) / 2;
            int sagGenislik = kullanilabilirGenislik - ortaBosluk - solGenislik;
            int sagX = disBosluk + solGenislik + ortaBosluk;
            int altBolumYukseklik = Math.Max(
                    180,
                    anaPanel.ClientSize.Height - altBolumY - altBosluk
                );
            sonSensorKayitlariBaslikLabel = new Label();
            sonSensorKayitlariBaslikLabel.Text = "SON SENSOR KAYITLARI";
            sonSensorKayitlariBaslikLabel.Font = new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold
                );
            sonSensorKayitlariBaslikLabel.ForeColor = baslikRengi;
            sonSensorKayitlariBaslikLabel.Location = new Point(disBosluk + 2, altBolumBaslikY);
            sonSensorKayitlariBaslikLabel.AutoSize = true;
            anaPanel.Controls.Add(sonSensorKayitlariBaslikLabel);
            uyariKayitlariBaslikLabel = new Label();
            uyariKayitlariBaslikLabel.Text = "UYARI KAYITLARI";
            uyariKayitlariBaslikLabel.Font = new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold
                );
            uyariKayitlariBaslikLabel.ForeColor = baslikRengi;
            uyariKayitlariBaslikLabel.Location = new Point(sagX + 2, altBolumBaslikY);
            uyariKayitlariBaslikLabel.AutoSize = true;
            anaPanel.Controls.Add(uyariKayitlariBaslikLabel);

            // SON SENSOR KAYITLARI TABLOSU
            sonSensorKayitlariTablosu = new DoubleBufferedDataGridView();
            sonSensorKayitlariTablosu.Location = new Point(disBosluk, altBolumY);
            sonSensorKayitlariTablosu.Size = new Size(solGenislik, altBolumYukseklik);
            sonSensorKayitlariTablosu.BackgroundColor = kartRengi;
            sonSensorKayitlariTablosu.BorderStyle = BorderStyle.FixedSingle;
            sonSensorKayitlariTablosu.AllowUserToAddRows = false;
            sonSensorKayitlariTablosu.AllowUserToDeleteRows = false;
            sonSensorKayitlariTablosu.ReadOnly = true;
            sonSensorKayitlariTablosu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            sonSensorKayitlariTablosu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            sonSensorKayitlariTablosu.RowHeadersVisible = false;
            sonSensorKayitlariTablosu.ScrollBars = ScrollBars.Both;
            
            TabloStiliniUygula(sonSensorKayitlariTablosu);
            sonSensorKayitlariTablosu.Columns.Add("timestamp","Zaman");
            sonSensorKayitlariTablosu.Columns.Add("konum","Konum");
            sonSensorKayitlariTablosu.Columns.Add("oda","Oda");
            sonSensorKayitlariTablosu.Columns.Add("sicaklik","Sicaklik");
            sonSensorKayitlariTablosu.Columns.Add("nem","Nem");
            sonSensorKayitlariTablosu.Columns.Add("mq2","MQ2 Durumu");
            sonSensorKayitlariTablosu.Columns.Add("mq8","MQ8 Durumu");
            anaPanel.Controls.Add(sonSensorKayitlariTablosu);

            // UYARI KAYITLARI PANELİ
            aktifUyarilarPaneli = new DoubleBufferedPanel();
            aktifUyarilarPaneli.Location = new Point(sagX, altBolumY);
            aktifUyarilarPaneli.Size = new Size(sagGenislik, altBolumYukseklik);
            aktifUyarilarPaneli.BackColor = kartRengi;
            aktifUyarilarPaneli.AutoScroll = true;
            aktifUyarilarPaneli.BorderStyle = BorderStyle.FixedSingle;
            anaPanel.Controls.Add(aktifUyarilarPaneli);
            aktifUyarilarLabel = new Label();
            aktifUyarilarLabel.Text = "Henuz uyari kaydi yok.";
            aktifUyarilarLabel.Font = new Font(
                    "Segoe UI",
                    10
                );
            aktifUyarilarLabel.ForeColor = ikincilYaziRengi;
            aktifUyarilarLabel.Location = new Point(20, 18);
            aktifUyarilarLabel.AutoSize = true;
            aktifUyarilarLabel.MaximumSize = new Size(Math.Max(100, aktifUyarilarPaneli.Width - 60), 0);
            aktifUyarilarPaneli.Controls.Add(aktifUyarilarLabel);
            AltBolumYerlesiminiGuncelle();
        }
    }

    internal sealed class DoubleBufferedFlowLayoutPanel : FlowLayoutPanel
    {
        public DoubleBufferedFlowLayoutPanel() => DoubleBuffered = true;
    }

    internal sealed class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel() => DoubleBuffered = true;
    }

    internal sealed class DoubleBufferedDataGridView : DataGridView
    {
        public DoubleBufferedDataGridView() => DoubleBuffered = true;
    }
}
