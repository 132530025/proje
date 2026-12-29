#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace Danismanlik.UI
{
    partial class DanismanFormu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblKullanici = new Label();
            btnDanismanlar = new Button();
            btnCikis = new Button();
            lblSaatler = new Label();
            lstSaatler = new ListBox();
            btnSaatKaldir = new Button();
            lblTarih = new Label();
            dtpTarih = new DateTimePicker();
            lblSaat = new Label();
            dtpSaat = new DateTimePicker();
            btnSaatEkle = new Button();
            lblSaatBilgi = new Label();
            lblMesaj = new Label();
            lblRandevular = new Label();
            cmbFiltreDurum = new ComboBox();
            lblAra = new Label();
            txtAra = new TextBox();
            lblFiltreTarih = new Label();
            dtpFiltreTarih = new DateTimePicker();
            btnYenile = new Button();
            dgvRandevular = new DataGridView();
            lblNot = new Label();
            txtNot = new TextBox();
            btnOnayla = new Button();
            btnTamamla = new Button();
            btnIptal = new Button();
            colNo = new DataGridViewTextBoxColumn();
            colOgrenciNo = new DataGridViewTextBoxColumn();
            colOgrenci = new DataGridViewTextBoxColumn();
            colTur = new DataGridViewTextBoxColumn();
            colBaslangic = new DataGridViewTextBoxColumn();
            colBitis = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            colKonu = new DataGridViewTextBoxColumn();
            colNot = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvRandevular).BeginInit();
            SuspendLayout();
            //
            // lblKullanici
            //
            lblKullanici.AutoSize = true;
            lblKullanici.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblKullanici.Location = new Point(20, 17);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(60, 15);
            lblKullanici.TabIndex = 0;
            lblKullanici.Text = "Danışman";
            //
            // btnDanismanlar
            //
            btnDanismanlar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDanismanlar.Location = new Point(700, 12);
            btnDanismanlar.Name = "btnDanismanlar";
            btnDanismanlar.Size = new Size(120, 30);
            btnDanismanlar.TabIndex = 1;
            btnDanismanlar.Text = "Danışmanlar...";
            btnDanismanlar.UseVisualStyleBackColor = true;
            btnDanismanlar.Click += BtnDanismanlar_Click;
            //
            // btnCikis
            //
            btnCikis.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCikis.DialogResult = DialogResult.OK;
            btnCikis.Location = new Point(830, 12);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(110, 30);
            btnCikis.TabIndex = 2;
            btnCikis.Text = "Çıkış Yap";
            btnCikis.UseVisualStyleBackColor = true;
            //
            // lblSaatler
            //
            lblSaatler.AutoSize = true;
            lblSaatler.Location = new Point(20, 60);
            lblSaatler.Name = "lblSaatler";
            lblSaatler.Size = new Size(60, 15);
            lblSaatler.TabIndex = 3;
            lblSaatler.Text = "Uygun saatlerim:";
            //
            // lstSaatler
            //
            lstSaatler.ItemHeight = 15;
            lstSaatler.Location = new Point(130, 57);
            lstSaatler.Name = "lstSaatler";
            lstSaatler.Size = new Size(260, 109);
            lstSaatler.TabIndex = 4;
            //
            // btnSaatKaldir
            //
            btnSaatKaldir.Location = new Point(130, 172);
            btnSaatKaldir.Name = "btnSaatKaldir";
            btnSaatKaldir.Size = new Size(130, 30);
            btnSaatKaldir.TabIndex = 5;
            btnSaatKaldir.Text = "Seçili Saati Kaldır";
            btnSaatKaldir.UseVisualStyleBackColor = true;
            btnSaatKaldir.Click += BtnSaatKaldir_Click;
            //
            // lblTarih
            //
            lblTarih.AutoSize = true;
            lblTarih.Location = new Point(420, 60);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(60, 15);
            lblTarih.TabIndex = 6;
            lblTarih.Text = "Tarih:";
            //
            // dtpTarih
            //
            dtpTarih.Format = DateTimePickerFormat.Short;
            dtpTarih.Location = new Point(480, 57);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(140, 23);
            dtpTarih.TabIndex = 7;
            //
            // lblSaat
            //
            lblSaat.AutoSize = true;
            lblSaat.Location = new Point(420, 95);
            lblSaat.Name = "lblSaat";
            lblSaat.Size = new Size(60, 15);
            lblSaat.TabIndex = 8;
            lblSaat.Text = "Saat:";
            //
            // dtpSaat
            //
            dtpSaat.CustomFormat = "HH:mm";
            dtpSaat.Format = DateTimePickerFormat.Custom;
            dtpSaat.Location = new Point(480, 92);
            dtpSaat.Name = "dtpSaat";
            dtpSaat.ShowUpDown = true;
            dtpSaat.Size = new Size(70, 23);
            dtpSaat.TabIndex = 9;
            //
            // btnSaatEkle
            //
            btnSaatEkle.Location = new Point(480, 125);
            btnSaatEkle.Name = "btnSaatEkle";
            btnSaatEkle.Size = new Size(140, 30);
            btnSaatEkle.TabIndex = 10;
            btnSaatEkle.Text = "Saat Ekle";
            btnSaatEkle.UseVisualStyleBackColor = true;
            btnSaatEkle.Click += BtnSaatEkle_Click;
            //
            // lblSaatBilgi
            //
            lblSaatBilgi.AutoSize = true;
            lblSaatBilgi.ForeColor = Color.DimGray;
            lblSaatBilgi.Location = new Point(420, 170);
            lblSaatBilgi.Name = "lblSaatBilgi";
            lblSaatBilgi.Size = new Size(60, 15);
            lblSaatBilgi.TabIndex = 11;
            lblSaatBilgi.Text = "Her saat 20 dakikadır.";
            //
            // lblMesaj
            //
            lblMesaj.AutoSize = true;
            lblMesaj.Location = new Point(20, 218);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(60, 15);
            lblMesaj.TabIndex = 12;
            lblMesaj.Text = "Uygun saatlerinizi ekleyin, gelen randevuları onaylayın.";
            //
            // lblRandevular
            //
            lblRandevular.AutoSize = true;
            lblRandevular.Location = new Point(20, 255);
            lblRandevular.Name = "lblRandevular";
            lblRandevular.Size = new Size(60, 15);
            lblRandevular.TabIndex = 13;
            lblRandevular.Text = "Randevular:";
            //
            // cmbFiltreDurum
            //
            cmbFiltreDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltreDurum.Items.AddRange(new object[] { "Tümü", "Bekliyor", "Onaylandı", "Tamamlandı", "İptal" });
            cmbFiltreDurum.Location = new Point(130, 252);
            cmbFiltreDurum.Name = "cmbFiltreDurum";
            cmbFiltreDurum.Size = new Size(120, 23);
            cmbFiltreDurum.TabIndex = 14;
            cmbFiltreDurum.SelectedIndexChanged += Filtre_Degisti;
            //
            // lblAra
            //
            lblAra.AutoSize = true;
            lblAra.Location = new Point(265, 255);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(60, 15);
            lblAra.TabIndex = 15;
            lblAra.Text = "Öğrenci no:";
            //
            // txtAra
            //
            txtAra.Location = new Point(340, 252);
            txtAra.MaxLength = 9;
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(110, 23);
            txtAra.TabIndex = 16;
            txtAra.TextChanged += Filtre_Degisti;
            //
            // lblFiltreTarih
            //
            lblFiltreTarih.AutoSize = true;
            lblFiltreTarih.Location = new Point(465, 255);
            lblFiltreTarih.Name = "lblFiltreTarih";
            lblFiltreTarih.Size = new Size(60, 15);
            lblFiltreTarih.TabIndex = 17;
            lblFiltreTarih.Text = "Gün:";
            //
            // dtpFiltreTarih
            //
            dtpFiltreTarih.Checked = false;
            dtpFiltreTarih.Format = DateTimePickerFormat.Short;
            dtpFiltreTarih.Location = new Point(500, 252);
            dtpFiltreTarih.Name = "dtpFiltreTarih";
            dtpFiltreTarih.ShowCheckBox = true;
            dtpFiltreTarih.Size = new Size(130, 23);
            dtpFiltreTarih.TabIndex = 18;
            dtpFiltreTarih.ValueChanged += Filtre_Degisti;
            //
            // btnYenile
            //
            btnYenile.Location = new Point(645, 248);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(90, 30);
            btnYenile.TabIndex = 19;
            btnYenile.Text = "Yenile";
            btnYenile.UseVisualStyleBackColor = true;
            btnYenile.Click += BtnYenile_Click;
            //
            // dgvRandevular
            //
            dgvRandevular.AllowUserToAddRows = false;
            dgvRandevular.AllowUserToDeleteRows = false;
            dgvRandevular.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRandevular.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRandevular.Columns.AddRange(new DataGridViewColumn[] { colNo, colOgrenciNo, colOgrenci, colTur, colBaslangic, colBitis, colDurum, colKonu, colNot });
            dgvRandevular.Location = new Point(20, 290);
            dgvRandevular.MultiSelect = false;
            dgvRandevular.Name = "dgvRandevular";
            dgvRandevular.ReadOnly = true;
            dgvRandevular.RowHeadersVisible = false;
            dgvRandevular.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRandevular.Size = new Size(920, 270);
            dgvRandevular.TabIndex = 20;
            //
            // lblNot
            //
            lblNot.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblNot.AutoSize = true;
            lblNot.Location = new Point(20, 582);
            lblNot.Name = "lblNot";
            lblNot.Size = new Size(60, 15);
            lblNot.TabIndex = 21;
            lblNot.Text = "Görüşme notu:";
            //
            // txtNot
            //
            txtNot.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtNot.Location = new Point(130, 579);
            txtNot.MaxLength = 500;
            txtNot.Name = "txtNot";
            txtNot.Size = new Size(400, 23);
            txtNot.TabIndex = 22;
            //
            // btnOnayla
            //
            btnOnayla.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnOnayla.Location = new Point(550, 574);
            btnOnayla.Name = "btnOnayla";
            btnOnayla.Size = new Size(110, 30);
            btnOnayla.TabIndex = 23;
            btnOnayla.Text = "Onayla";
            btnOnayla.UseVisualStyleBackColor = true;
            btnOnayla.Click += BtnOnayla_Click;
            //
            // btnTamamla
            //
            btnTamamla.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnTamamla.Location = new Point(670, 574);
            btnTamamla.Name = "btnTamamla";
            btnTamamla.Size = new Size(110, 30);
            btnTamamla.TabIndex = 24;
            btnTamamla.Text = "Tamamla";
            btnTamamla.UseVisualStyleBackColor = true;
            btnTamamla.Click += BtnTamamla_Click;
            //
            // btnIptal
            //
            btnIptal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnIptal.Location = new Point(790, 574);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(110, 30);
            btnIptal.TabIndex = 25;
            btnIptal.Text = "İptal Et";
            btnIptal.UseVisualStyleBackColor = true;
            btnIptal.Click += BtnIptal_Click;
            //
            // colNo
            //
            colNo.FillWeight = 30F;
            colNo.HeaderText = "No";
            colNo.Name = "colNo";
            colNo.ReadOnly = true;
            //
            // colOgrenciNo
            //
            colOgrenciNo.FillWeight = 70F;
            colOgrenciNo.HeaderText = "Öğrenci no";
            colOgrenciNo.Name = "colOgrenciNo";
            colOgrenciNo.ReadOnly = true;
            //
            // colOgrenci
            //
            colOgrenci.FillWeight = 90F;
            colOgrenci.HeaderText = "Öğrenci";
            colOgrenci.Name = "colOgrenci";
            colOgrenci.ReadOnly = true;
            //
            // colTur
            //
            colTur.FillWeight = 60F;
            colTur.HeaderText = "Tür";
            colTur.Name = "colTur";
            colTur.ReadOnly = true;
            //
            // colBaslangic
            //
            colBaslangic.FillWeight = 95F;
            colBaslangic.HeaderText = "Başlangıç";
            colBaslangic.Name = "colBaslangic";
            colBaslangic.ReadOnly = true;
            //
            // colBitis
            //
            colBitis.FillWeight = 45F;
            colBitis.HeaderText = "Bitiş";
            colBitis.Name = "colBitis";
            colBitis.ReadOnly = true;
            //
            // colDurum
            //
            colDurum.FillWeight = 75F;
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            //
            // colKonu
            //
            colKonu.FillWeight = 120F;
            colKonu.HeaderText = "Konu";
            colKonu.Name = "colKonu";
            colKonu.ReadOnly = true;
            //
            // colNot
            //
            colNot.FillWeight = 120F;
            colNot.HeaderText = "Görüşme notu";
            colNot.Name = "colNot";
            colNot.ReadOnly = true;
            //
            // DanismanFormu
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 620);
            Controls.Add(btnIptal);
            Controls.Add(btnTamamla);
            Controls.Add(btnOnayla);
            Controls.Add(txtNot);
            Controls.Add(lblNot);
            Controls.Add(dgvRandevular);
            Controls.Add(btnYenile);
            Controls.Add(dtpFiltreTarih);
            Controls.Add(lblFiltreTarih);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(cmbFiltreDurum);
            Controls.Add(lblRandevular);
            Controls.Add(lblMesaj);
            Controls.Add(lblSaatBilgi);
            Controls.Add(btnSaatEkle);
            Controls.Add(dtpSaat);
            Controls.Add(lblSaat);
            Controls.Add(dtpTarih);
            Controls.Add(lblTarih);
            Controls.Add(btnSaatKaldir);
            Controls.Add(lstSaatler);
            Controls.Add(lblSaatler);
            Controls.Add(btnCikis);
            Controls.Add(btnDanismanlar);
            Controls.Add(lblKullanici);
            StartPosition = FormStartPosition.CenterScreen;
            Name = "DanismanFormu";
            Text = "Danışman Ekranı";
            ((System.ComponentModel.ISupportInitialize)dgvRandevular).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKullanici;
        private Button btnDanismanlar;
        private Button btnCikis;
        private Label lblSaatler;
        private ListBox lstSaatler;
        private Button btnSaatKaldir;
        private Label lblTarih;
        private DateTimePicker dtpTarih;
        private Label lblSaat;
        private DateTimePicker dtpSaat;
        private Button btnSaatEkle;
        private Label lblSaatBilgi;
        private Label lblMesaj;
        private Label lblRandevular;
        private ComboBox cmbFiltreDurum;
        private Label lblAra;
        private TextBox txtAra;
        private Label lblFiltreTarih;
        private DateTimePicker dtpFiltreTarih;
        private Button btnYenile;
        private DataGridView dgvRandevular;
        private Label lblNot;
        private TextBox txtNot;
        private Button btnOnayla;
        private Button btnTamamla;
        private Button btnIptal;
        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colOgrenciNo;
        private DataGridViewTextBoxColumn colOgrenci;
        private DataGridViewTextBoxColumn colTur;
        private DataGridViewTextBoxColumn colBaslangic;
        private DataGridViewTextBoxColumn colBitis;
        private DataGridViewTextBoxColumn colDurum;
        private DataGridViewTextBoxColumn colKonu;
        private DataGridViewTextBoxColumn colNot;
    }
}
