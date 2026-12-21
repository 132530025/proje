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
            dgvRandevular.Location = new Point(20, 245);
            dgvRandevular.Name = "dgvRandevular";
            dgvRandevular.ReadOnly = true;
            dgvRandevular.RowHeadersVisible = false;
            dgvRandevular.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRandevular.Size = new Size(840, 250);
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
            // RandevuFormu
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 515);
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
    }
}
