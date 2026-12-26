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
            lblAd = new Label();
            txtAd = new TextBox();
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
            lblAd.Size = new Size(55, 15);
            lblAd.TabIndex = 0;
            lblAd.Text = "Ad soyad:";
            //
            // txtAd
            //
            txtAd.Location = new Point(85, 15);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(220, 23);
            txtAd.TabIndex = 1;
            //
            // btnEkle
            //
            btnEkle.Location = new Point(315, 13);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(75, 27);
            btnEkle.TabIndex = 2;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += BtnEkle_Click;
            //
            // lstDanismanlar
            //
            lstDanismanlar.ItemHeight = 15;
            lstDanismanlar.Location = new Point(15, 55);
            lstDanismanlar.Name = "lstDanismanlar";
            lstDanismanlar.Size = new Size(290, 154);
            lstDanismanlar.TabIndex = 3;
            //
            // btnPasifeAl
            //
            btnPasifeAl.Location = new Point(315, 55);
            btnPasifeAl.Name = "btnPasifeAl";
            btnPasifeAl.Size = new Size(75, 27);
            btnPasifeAl.TabIndex = 4;
            btnPasifeAl.Text = "Pasife Al";
            btnPasifeAl.UseVisualStyleBackColor = true;
            btnPasifeAl.Click += BtnPasifeAl_Click;
            //
            // lblMesaj
            //
            lblMesaj.AutoSize = true;
            lblMesaj.Location = new Point(15, 222);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(150, 15);
            lblMesaj.TabIndex = 5;
            lblMesaj.Text = "Yeni danışmanın adını girin.";
            //
            // btnKapat
            //
            btnKapat.DialogResult = DialogResult.OK;
            btnKapat.Location = new Point(315, 215);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(75, 27);
            btnKapat.TabIndex = 6;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            //
            // DanismanFormu
            //
            AcceptButton = btnEkle;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(405, 255);
            Controls.Add(btnKapat);
            Controls.Add(lblMesaj);
            Controls.Add(btnPasifeAl);
            Controls.Add(lstDanismanlar);
            Controls.Add(btnEkle);
            Controls.Add(txtAd);
            Controls.Add(lblAd);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DanismanFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Danışmanlar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAd;
        private TextBox txtAd;
        private Button btnEkle;
        private ListBox lstDanismanlar;
        private Button btnPasifeAl;
        private Label lblMesaj;
        private Button btnKapat;
    }
}
