#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace Danismanlik.UI
{
    partial class DanismanListesiFormu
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
            lblAd = new Label();
            txtAd = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            btnEkle = new Button();
            lstDanismanlar = new ListBox();
            btnPasifeAl = new Button();
            lblMesaj = new Label();
            btnKapat = new Button();
            SuspendLayout();
            //
            // lblAd
            //
            lblAd.AutoSize = true;
            lblAd.Location = new Point(15, 18);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(60, 15);
            lblAd.TabIndex = 0;
            lblAd.Text = "Ad soyad:";
            //
            // txtAd
            //
            txtAd.Location = new Point(95, 15);
            txtAd.MaxLength = 100;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(220, 23);
            txtAd.TabIndex = 1;
            //
            // lblSifre
            //
            lblSifre.AutoSize = true;
            lblSifre.Location = new Point(15, 53);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(60, 15);
            lblSifre.TabIndex = 2;
            lblSifre.Text = "İlk şifre:";
            //
            // txtSifre
            //
            txtSifre.Location = new Point(95, 50);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(220, 23);
            txtSifre.TabIndex = 3;
            txtSifre.UseSystemPasswordChar = true;
            //
            // btnEkle
            //
            btnEkle.Location = new Point(325, 13);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(80, 30);
            btnEkle.TabIndex = 4;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += BtnEkle_Click;
            //
            // lstDanismanlar
            //
            lstDanismanlar.ItemHeight = 15;
            lstDanismanlar.Location = new Point(15, 90);
            lstDanismanlar.Name = "lstDanismanlar";
            lstDanismanlar.Size = new Size(300, 154);
            lstDanismanlar.TabIndex = 5;
            //
            // btnPasifeAl
            //
            btnPasifeAl.Location = new Point(325, 90);
            btnPasifeAl.Name = "btnPasifeAl";
            btnPasifeAl.Size = new Size(80, 30);
            btnPasifeAl.TabIndex = 6;
            btnPasifeAl.Text = "Pasife Al";
            btnPasifeAl.UseVisualStyleBackColor = true;
            btnPasifeAl.Click += BtnPasifeAl_Click;
            //
            // lblMesaj
            //
            lblMesaj.AutoSize = true;
            lblMesaj.Location = new Point(15, 265);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(60, 15);
            lblMesaj.TabIndex = 7;
            lblMesaj.Text = "Yeni danışmanın adını ve ilk şifresini girin.";
            //
            // btnKapat
            //
            btnKapat.DialogResult = DialogResult.OK;
            btnKapat.Location = new Point(325, 214);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(80, 30);
            btnKapat.TabIndex = 8;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            //
            // DanismanListesiFormu
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 300);
            Controls.Add(btnKapat);
            Controls.Add(lblMesaj);
            Controls.Add(btnPasifeAl);
            Controls.Add(lstDanismanlar);
            Controls.Add(btnEkle);
            Controls.Add(txtSifre);
            Controls.Add(lblSifre);
            Controls.Add(txtAd);
            Controls.Add(lblAd);
            AcceptButton = btnEkle;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "DanismanListesiFormu";
            Text = "Danışmanlar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAd;
        private TextBox txtAd;
        private Label lblSifre;
        private TextBox txtSifre;
        private Button btnEkle;
        private ListBox lstDanismanlar;
        private Button btnPasifeAl;
        private Label lblMesaj;
        private Button btnKapat;
    }
}
