#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace Danismanlik.UI
{
    partial class OgrenciFormu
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
            btnCikis = new Button();
            lblDanisman = new Label();
            cmbDanisman = new ComboBox();
            lblSaat = new Label();
            cmbSaat = new ComboBox();
            lblSaatBilgi = new Label();
            lblTur = new Label();
            cmbTur = new ComboBox();
            lblTurAciklama = new Label();
            lblKonu = new Label();
            txtKonu = new TextBox();
            btnAl = new Button();
            lblMesaj = new Label();
            lblRandevular = new Label();
            cmbFiltreDurum = new ComboBox();
            btnYenile = new Button();
            dgvRandevular = new DataGridView();
            btnIptal = new Button();
            colNo = new DataGridViewTextBoxColumn();
            colDanisman = new DataGridViewTextBoxColumn();
            colTur = new DataGridViewTextBoxColumn();
            colBaslangic = new DataGridViewTextBoxColumn();
            colBitis = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            colKonu = new DataGridViewTextBoxColumn();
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
            lblKullanici.Text = "Öğrenci";
            //
            // btnCikis
            //
            btnCikis.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCikis.DialogResult = DialogResult.OK;
            btnCikis.Location = new Point(750, 12);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(110, 30);
            btnCikis.TabIndex = 1;
            btnCikis.Text = "Çıkış Yap";
            btnCikis.UseVisualStyleBackColor = true;
            //
            // lblDanisman
            //
            lblDanisman.AutoSize = true;
            lblDanisman.Location = new Point(20, 60);
            lblDanisman.Name = "lblDanisman";
            lblDanisman.Size = new Size(60, 15);
            lblDanisman.TabIndex = 2;
            lblDanisman.Text = "Danışman:";
            //
            // cmbDanisman
            //
            cmbDanisman.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDanisman.Location = new Point(130, 57);
            cmbDanisman.Name = "cmbDanisman";
            cmbDanisman.Size = new Size(260, 23);
            cmbDanisman.TabIndex = 3;
            cmbDanisman.SelectedIndexChanged += CmbDanisman_SelectedIndexChanged;
            //
            // lblSaat
            //
            lblSaat.AutoSize = true;
            lblSaat.Location = new Point(20, 95);
            lblSaat.Name = "lblSaat";
            lblSaat.Size = new Size(60, 15);
            lblSaat.TabIndex = 4;
            lblSaat.Text = "Boş saatler:";
            //
            // cmbSaat
            //
            cmbSaat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSaat.Location = new Point(130, 92);
            cmbSaat.Name = "cmbSaat";
            cmbSaat.Size = new Size(260, 23);
            cmbSaat.TabIndex = 5;
            //
            // lblSaatBilgi
            //
            lblSaatBilgi.AutoSize = true;
            lblSaatBilgi.ForeColor = Color.DimGray;
            lblSaatBilgi.Location = new Point(405, 95);
            lblSaatBilgi.Name = "lblSaatBilgi";
            lblSaatBilgi.Size = new Size(60, 15);
            lblSaatBilgi.TabIndex = 6;
            lblSaatBilgi.Text = "";
            //
            // lblTur
            //
            lblTur.AutoSize = true;
            lblTur.Location = new Point(20, 130);
            lblTur.Name = "lblTur";
            lblTur.Size = new Size(60, 15);
            lblTur.TabIndex = 7;
            lblTur.Text = "Görüşme türü:";
            //
            // cmbTur
            //
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.Location = new Point(130, 127);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(260, 23);
            cmbTur.TabIndex = 8;
            cmbTur.SelectedIndexChanged += CmbTur_SelectedIndexChanged;
            //
            // lblTurAciklama
            //
            lblTurAciklama.AutoSize = true;
            lblTurAciklama.ForeColor = Color.DimGray;
            lblTurAciklama.Location = new Point(405, 130);
            lblTurAciklama.Name = "lblTurAciklama";
            lblTurAciklama.Size = new Size(60, 15);
            lblTurAciklama.TabIndex = 9;
            lblTurAciklama.Text = "";
            //
            // lblKonu
            //
            lblKonu.AutoSize = true;
            lblKonu.Location = new Point(20, 165);
            lblKonu.Name = "lblKonu";
            lblKonu.Size = new Size(60, 15);
            lblKonu.TabIndex = 10;
            lblKonu.Text = "Konu:";
            //
            // txtKonu
            //
            txtKonu.Location = new Point(130, 162);
            txtKonu.MaxLength = 200;
            txtKonu.Name = "txtKonu";
            txtKonu.Size = new Size(400, 23);
            txtKonu.TabIndex = 11;
            //
            // btnAl
            //
            btnAl.Location = new Point(130, 197);
            btnAl.Name = "btnAl";
            btnAl.Size = new Size(140, 30);
            btnAl.TabIndex = 12;
            btnAl.Text = "Randevu Al";
            btnAl.UseVisualStyleBackColor = true;
            btnAl.Click += BtnAl_Click;
            //
            // lblMesaj
            //
            lblMesaj.AutoSize = true;
            lblMesaj.Location = new Point(285, 205);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(60, 15);
            lblMesaj.TabIndex = 13;
            lblMesaj.Text = "Danışman ve saat seçip konuyu yazın.";
            //
            // lblRandevular
            //
            lblRandevular.AutoSize = true;
            lblRandevular.Location = new Point(20, 255);
            lblRandevular.Name = "lblRandevular";
            lblRandevular.Size = new Size(60, 15);
            lblRandevular.TabIndex = 14;
            lblRandevular.Text = "Randevularım:";
            //
            // cmbFiltreDurum
            //
            cmbFiltreDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltreDurum.Items.AddRange(new object[] { "Tümü", "Bekliyor", "Onaylandı", "Tamamlandı", "İptal" });
            cmbFiltreDurum.Location = new Point(130, 252);
            cmbFiltreDurum.Name = "cmbFiltreDurum";
            cmbFiltreDurum.Size = new Size(140, 23);
            cmbFiltreDurum.TabIndex = 15;
            cmbFiltreDurum.SelectedIndexChanged += Filtre_Degisti;
            //
            // btnYenile
            //
            btnYenile.Location = new Point(285, 248);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(90, 30);
            btnYenile.TabIndex = 16;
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
            dgvRandevular.Columns.AddRange(new DataGridViewColumn[] { colNo, colDanisman, colTur, colBaslangic, colBitis, colDurum, colKonu });
            dgvRandevular.Location = new Point(20, 290);
            dgvRandevular.MultiSelect = false;
            dgvRandevular.Name = "dgvRandevular";
            dgvRandevular.ReadOnly = true;
            dgvRandevular.RowHeadersVisible = false;
            dgvRandevular.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRandevular.Size = new Size(840, 195);
            dgvRandevular.TabIndex = 17;
            //
            // btnIptal
            //
            btnIptal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnIptal.Location = new Point(20, 497);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(150, 30);
            btnIptal.TabIndex = 18;
            btnIptal.Text = "Randevuyu İptal Et";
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
            // colDanisman
            //
            colDanisman.FillWeight = 110F;
            colDanisman.HeaderText = "Danışman";
            colDanisman.Name = "colDanisman";
            colDanisman.ReadOnly = true;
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
            // OgrenciFormu
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 540);
            Controls.Add(btnIptal);
            Controls.Add(dgvRandevular);
            Controls.Add(btnYenile);
            Controls.Add(cmbFiltreDurum);
            Controls.Add(lblRandevular);
            Controls.Add(lblMesaj);
            Controls.Add(btnAl);
            Controls.Add(txtKonu);
            Controls.Add(lblKonu);
            Controls.Add(lblTurAciklama);
            Controls.Add(cmbTur);
            Controls.Add(lblTur);
            Controls.Add(lblSaatBilgi);
            Controls.Add(cmbSaat);
            Controls.Add(lblSaat);
            Controls.Add(cmbDanisman);
            Controls.Add(lblDanisman);
            Controls.Add(btnCikis);
            Controls.Add(lblKullanici);
            AcceptButton = btnAl;
            StartPosition = FormStartPosition.CenterScreen;
            Name = "OgrenciFormu";
            Text = "Öğrenci Ekranı";
            ((System.ComponentModel.ISupportInitialize)dgvRandevular).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKullanici;
        private Button btnCikis;
        private Label lblDanisman;
        private ComboBox cmbDanisman;
        private Label lblSaat;
        private ComboBox cmbSaat;
        private Label lblSaatBilgi;
        private Label lblTur;
        private ComboBox cmbTur;
        private Label lblTurAciklama;
        private Label lblKonu;
        private TextBox txtKonu;
        private Button btnAl;
        private Label lblMesaj;
        private Label lblRandevular;
        private ComboBox cmbFiltreDurum;
        private Button btnYenile;
        private DataGridView dgvRandevular;
        private Button btnIptal;
        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colDanisman;
        private DataGridViewTextBoxColumn colTur;
        private DataGridViewTextBoxColumn colBaslangic;
        private DataGridViewTextBoxColumn colBitis;
        private DataGridViewTextBoxColumn colDurum;
        private DataGridViewTextBoxColumn colKonu;
    }
}
