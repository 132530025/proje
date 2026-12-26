#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace Danismanlik.UI
{
    partial class RandevuFormu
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
            lblDanisman = new Label();
            cmbDanisman = new ComboBox();
            lblTarih = new Label();
            dtpTarih = new DateTimePicker();
            lblSaat = new Label();
            dtpSaat = new DateTimePicker();
            lblTur = new Label();
            cmbTur = new ComboBox();
            lblTurAciklama = new Label();
            lblOgrenciNo = new Label();
            txtOgrenciNo = new TextBox();
            lblKonu = new Label();
            txtKonu = new TextBox();
            btnOlustur = new Button();
            lblMesaj = new Label();
            dgvRandevular = new DataGridView();
            colNo = new DataGridViewTextBoxColumn();
            colDanisman = new DataGridViewTextBoxColumn();
            colOgrenciNo = new DataGridViewTextBoxColumn();
            colTur = new DataGridViewTextBoxColumn();
            colBaslangic = new DataGridViewTextBoxColumn();
            colBitis = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            colKonu = new DataGridViewTextBoxColumn();
            lblNot = new Label();
            txtNot = new TextBox();
            btnOnayla = new Button();
            btnTamamla = new Button();
            btnIptal = new Button();
            lblFiltre = new Label();
            cmbFiltreDanisman = new ComboBox();
            cmbFiltreDurum = new ComboBox();
            lblAra = new Label();
            txtAra = new TextBox();
            btnDanismanlar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRandevular).BeginInit();
            SuspendLayout();
            //
            // lblDanisman
            //
            lblDanisman.AutoSize = true;
            lblDanisman.Location = new Point(20, 20);
            lblDanisman.Name = "lblDanisman";
            lblDanisman.Size = new Size(61, 15);
            lblDanisman.TabIndex = 0;
            lblDanisman.Text = "Danışman:";
            //
            // cmbDanisman
            //
            cmbDanisman.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDanisman.Location = new Point(130, 17);
            cmbDanisman.Name = "cmbDanisman";
            cmbDanisman.Size = new Size(220, 23);
            cmbDanisman.TabIndex = 1;
            //
            // lblTarih
            //
            lblTarih.AutoSize = true;
            lblTarih.Location = new Point(20, 55);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(34, 15);
            lblTarih.TabIndex = 2;
            lblTarih.Text = "Tarih:";
            //
            // dtpTarih
            //
            dtpTarih.Format = DateTimePickerFormat.Short;
            dtpTarih.Location = new Point(130, 52);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(120, 23);
            dtpTarih.TabIndex = 3;
            //
            // lblSaat
            //
            lblSaat.AutoSize = true;
            lblSaat.Location = new Point(265, 55);
            lblSaat.Name = "lblSaat";
            lblSaat.Size = new Size(33, 15);
            lblSaat.TabIndex = 4;
            lblSaat.Text = "Saat:";
            //
            // dtpSaat
            //
            dtpSaat.CustomFormat = "HH:mm";
            dtpSaat.Format = DateTimePickerFormat.Custom;
            dtpSaat.Location = new Point(305, 52);
            dtpSaat.Name = "dtpSaat";
            dtpSaat.ShowUpDown = true;
            dtpSaat.Size = new Size(70, 23);
            dtpSaat.TabIndex = 5;
            //
            // lblTur
            //
            lblTur.AutoSize = true;
            lblTur.Location = new Point(20, 90);
            lblTur.Name = "lblTur";
            lblTur.Size = new Size(85, 15);
            lblTur.TabIndex = 6;
            lblTur.Text = "Görüşme türü:";
            //
            // cmbTur
            //
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.Location = new Point(130, 87);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(120, 23);
            cmbTur.TabIndex = 7;
            cmbTur.SelectedIndexChanged += CmbTur_SelectedIndexChanged;
            //
            // lblTurAciklama
            //
            lblTurAciklama.AutoSize = true;
            lblTurAciklama.ForeColor = Color.DimGray;
            lblTurAciklama.Location = new Point(265, 90);
            lblTurAciklama.Name = "lblTurAciklama";
            lblTurAciklama.Size = new Size(0, 15);
            lblTurAciklama.TabIndex = 8;
            //
            // lblOgrenciNo
            //
            lblOgrenciNo.AutoSize = true;
            lblOgrenciNo.Location = new Point(20, 125);
            lblOgrenciNo.Name = "lblOgrenciNo";
            lblOgrenciNo.Size = new Size(72, 15);
            lblOgrenciNo.TabIndex = 9;
            lblOgrenciNo.Text = "Öğrenci no:";
            //
            // txtOgrenciNo
            //
            txtOgrenciNo.Location = new Point(130, 122);
            txtOgrenciNo.Name = "txtOgrenciNo";
            txtOgrenciNo.Size = new Size(120, 23);
            txtOgrenciNo.TabIndex = 10;
            //
            // lblKonu
            //
            lblKonu.AutoSize = true;
            lblKonu.Location = new Point(20, 160);
            lblKonu.Name = "lblKonu";
            lblKonu.Size = new Size(38, 15);
            lblKonu.TabIndex = 11;
            lblKonu.Text = "Konu:";
            //
            // txtKonu
            //
            txtKonu.Location = new Point(130, 157);
            txtKonu.Name = "txtKonu";
            txtKonu.Size = new Size(400, 23);
            txtKonu.TabIndex = 12;
            //
            // btnOlustur
            //
            btnOlustur.Location = new Point(130, 195);
            btnOlustur.Name = "btnOlustur";
            btnOlustur.Size = new Size(140, 30);
            btnOlustur.TabIndex = 13;
            btnOlustur.Text = "Randevu Oluştur";
            btnOlustur.UseVisualStyleBackColor = true;
            btnOlustur.Click += BtnOlustur_Click;
            //
            // lblMesaj
            //
            lblMesaj.AutoSize = true;
            lblMesaj.Location = new Point(290, 203);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(160, 15);
            lblMesaj.TabIndex = 14;
            lblMesaj.Text = "Randevu bilgilerini girin.";
            //
            // dgvRandevular
            //
            dgvRandevular.AllowUserToAddRows = false;
            dgvRandevular.AllowUserToDeleteRows = false;
            dgvRandevular.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRandevular.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRandevular.Columns.AddRange(new DataGridViewColumn[] { colNo, colDanisman, colOgrenciNo, colTur, colBaslangic, colBitis, colDurum, colKonu });
            dgvRandevular.Location = new Point(20, 280);
            dgvRandevular.Name = "dgvRandevular";
            dgvRandevular.ReadOnly = true;
            dgvRandevular.RowHeadersVisible = false;
            dgvRandevular.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRandevular.Size = new Size(840, 215);
            dgvRandevular.TabIndex = 15;
            //
            // colNo
            //
            colNo.FillWeight = 40F;
            colNo.HeaderText = "No";
            colNo.Name = "colNo";
            colNo.ReadOnly = true;
            //
            // colDanisman
            //
            colDanisman.HeaderText = "Danışman";
            colDanisman.Name = "colDanisman";
            colDanisman.ReadOnly = true;
            //
            // colOgrenciNo
            //
            colOgrenciNo.FillWeight = 70F;
            colOgrenciNo.HeaderText = "Öğrenci no";
            colOgrenciNo.Name = "colOgrenciNo";
            colOgrenciNo.ReadOnly = true;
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
            colBaslangic.HeaderText = "Başlangıç";
            colBaslangic.Name = "colBaslangic";
            colBaslangic.ReadOnly = true;
            //
            // colBitis
            //
            colBitis.FillWeight = 50F;
            colBitis.HeaderText = "Bitiş";
            colBitis.Name = "colBitis";
            colBitis.ReadOnly = true;
            //
            // colDurum
            //
            colDurum.FillWeight = 70F;
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            //
            // colKonu
            //
            colKonu.HeaderText = "Konu";
            colKonu.Name = "colKonu";
            colKonu.ReadOnly = true;
            //
            // lblNot
            //
            lblNot.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblNot.AutoSize = true;
            lblNot.Location = new Point(20, 515);
            lblNot.Name = "lblNot";
            lblNot.Size = new Size(86, 15);
            lblNot.TabIndex = 16;
            lblNot.Text = "Görüşme notu:";
            //
            // txtNot
            //
            txtNot.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtNot.Location = new Point(130, 512);
            txtNot.Name = "txtNot";
            txtNot.Size = new Size(330, 23);
            txtNot.TabIndex = 17;
            //
            // btnOnayla
            //
            btnOnayla.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnOnayla.Location = new Point(480, 508);
            btnOnayla.Name = "btnOnayla";
            btnOnayla.Size = new Size(110, 30);
            btnOnayla.TabIndex = 18;
            btnOnayla.Text = "Onayla";
            btnOnayla.UseVisualStyleBackColor = true;
            btnOnayla.Click += BtnOnayla_Click;
            //
            // btnTamamla
            //
            btnTamamla.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnTamamla.Location = new Point(600, 508);
            btnTamamla.Name = "btnTamamla";
            btnTamamla.Size = new Size(110, 30);
            btnTamamla.TabIndex = 19;
            btnTamamla.Text = "Tamamla";
            btnTamamla.UseVisualStyleBackColor = true;
            btnTamamla.Click += BtnTamamla_Click;
            //
            // btnIptal
            //
            btnIptal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnIptal.Location = new Point(720, 508);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(110, 30);
            btnIptal.TabIndex = 20;
            btnIptal.Text = "İptal Et";
            btnIptal.UseVisualStyleBackColor = true;
            btnIptal.Click += BtnIptal_Click;
            //
            // lblFiltre
            //
            lblFiltre.AutoSize = true;
            lblFiltre.Location = new Point(20, 250);
            lblFiltre.Name = "lblFiltre";
            lblFiltre.Size = new Size(38, 15);
            lblFiltre.TabIndex = 21;
            lblFiltre.Text = "Filtre:";
            //
            // cmbFiltreDanisman
            //
            cmbFiltreDanisman.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltreDanisman.Location = new Point(130, 246);
            cmbFiltreDanisman.Name = "cmbFiltreDanisman";
            cmbFiltreDanisman.Size = new Size(220, 23);
            cmbFiltreDanisman.TabIndex = 22;
            cmbFiltreDanisman.SelectedIndexChanged += Filtre_Degisti;
            //
            // cmbFiltreDurum
            //
            cmbFiltreDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltreDurum.Items.AddRange(new object[] { "Tümü", "Bekliyor", "Onaylandı", "Tamamlandı", "İptal" });
            cmbFiltreDurum.Location = new Point(360, 246);
            cmbFiltreDurum.Name = "cmbFiltreDurum";
            cmbFiltreDurum.Size = new Size(120, 23);
            cmbFiltreDurum.TabIndex = 23;
            cmbFiltreDurum.SelectedIndexChanged += Filtre_Degisti;
            //
            // lblAra
            //
            lblAra.AutoSize = true;
            lblAra.Location = new Point(500, 250);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(72, 15);
            lblAra.TabIndex = 24;
            lblAra.Text = "Öğrenci no:";
            //
            // txtAra
            //
            txtAra.Location = new Point(580, 246);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(120, 23);
            txtAra.TabIndex = 25;
            txtAra.TextChanged += Filtre_Degisti;
            //
            // btnDanismanlar
            //
            btnDanismanlar.Location = new Point(360, 15);
            btnDanismanlar.Name = "btnDanismanlar";
            btnDanismanlar.Size = new Size(110, 27);
            btnDanismanlar.TabIndex = 26;
            btnDanismanlar.Text = "Danışmanlar...";
            btnDanismanlar.UseVisualStyleBackColor = true;
            btnDanismanlar.Click += BtnDanismanlar_Click;
            //
            // RandevuFormu
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 555);
            Controls.Add(btnDanismanlar);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(cmbFiltreDurum);
            Controls.Add(cmbFiltreDanisman);
            Controls.Add(lblFiltre);
            Controls.Add(btnIptal);
            Controls.Add(btnTamamla);
            Controls.Add(btnOnayla);
            Controls.Add(txtNot);
            Controls.Add(lblNot);
            Controls.Add(dgvRandevular);
            Controls.Add(lblMesaj);
            Controls.Add(btnOlustur);
            Controls.Add(txtKonu);
            Controls.Add(lblKonu);
            Controls.Add(txtOgrenciNo);
            Controls.Add(lblOgrenciNo);
            Controls.Add(lblTurAciklama);
            Controls.Add(cmbTur);
            Controls.Add(lblTur);
            Controls.Add(dtpSaat);
            Controls.Add(lblSaat);
            Controls.Add(dtpTarih);
            Controls.Add(lblTarih);
            Controls.Add(cmbDanisman);
            Controls.Add(lblDanisman);
            Name = "RandevuFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Akademik Danışmanlık Randevuları";
            ((System.ComponentModel.ISupportInitialize)dgvRandevular).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDanisman;
        private ComboBox cmbDanisman;
        private Label lblTarih;
        private DateTimePicker dtpTarih;
        private Label lblSaat;
        private DateTimePicker dtpSaat;
        private Label lblTur;
        private ComboBox cmbTur;
        private Label lblTurAciklama;
        private Label lblOgrenciNo;
        private TextBox txtOgrenciNo;
        private Label lblKonu;
        private TextBox txtKonu;
        private Button btnOlustur;
        private Label lblMesaj;
        private DataGridView dgvRandevular;
        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colDanisman;
        private DataGridViewTextBoxColumn colOgrenciNo;
        private DataGridViewTextBoxColumn colTur;
        private DataGridViewTextBoxColumn colBaslangic;
        private DataGridViewTextBoxColumn colBitis;
        private DataGridViewTextBoxColumn colDurum;
        private DataGridViewTextBoxColumn colKonu;
        private Label lblNot;
        private TextBox txtNot;
        private Button btnOnayla;
        private Button btnTamamla;
        private Button btnIptal;
        private Label lblFiltre;
        private ComboBox cmbFiltreDanisman;
        private ComboBox cmbFiltreDurum;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnDanismanlar;
    }
}
