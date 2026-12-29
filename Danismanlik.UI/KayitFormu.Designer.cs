#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace Danismanlik.UI
{
    partial class KayitFormu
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
            lblOgrenciNo = new Label();
            txtOgrenciNo = new TextBox();
            lblAdSoyad = new Label();
            txtAdSoyad = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            lblSifreTekrar = new Label();
            txtSifreTekrar = new TextBox();
            btnKaydet = new Button();
            btnKapat = new Button();
            lblMesaj = new Label();
            SuspendLayout();
            //
            // lblOgrenciNo
            //
            lblOgrenciNo.AutoSize = true;
            lblOgrenciNo.Location = new Point(20, 23);
            lblOgrenciNo.Name = "lblOgrenciNo";
            lblOgrenciNo.Size = new Size(60, 15);
            lblOgrenciNo.TabIndex = 0;
            lblOgrenciNo.Text = "Öğrenci no:";
            //
            // txtOgrenciNo
            //
            txtOgrenciNo.Location = new Point(130, 20);
            txtOgrenciNo.MaxLength = 9;
            txtOgrenciNo.Name = "txtOgrenciNo";
            txtOgrenciNo.Size = new Size(240, 23);
            txtOgrenciNo.TabIndex = 1;
            //
            // lblAdSoyad
            //
            lblAdSoyad.AutoSize = true;
            lblAdSoyad.Location = new Point(20, 58);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Size = new Size(60, 15);
            lblAdSoyad.TabIndex = 2;
            lblAdSoyad.Text = "Ad soyad:";
            //
            // txtAdSoyad
            //
            txtAdSoyad.Location = new Point(130, 55);
            txtAdSoyad.MaxLength = 100;
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(240, 23);
            txtAdSoyad.TabIndex = 3;
            //
            // lblSifre
            //
            lblSifre.AutoSize = true;
            lblSifre.Location = new Point(20, 93);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(60, 15);
            lblSifre.TabIndex = 4;
            lblSifre.Text = "Şifre:";
            //
            // txtSifre
            //
            txtSifre.Location = new Point(130, 90);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(240, 23);
            txtSifre.TabIndex = 5;
            txtSifre.UseSystemPasswordChar = true;
            //
            // lblSifreTekrar
            //
            lblSifreTekrar.AutoSize = true;
            lblSifreTekrar.Location = new Point(20, 128);
            lblSifreTekrar.Name = "lblSifreTekrar";
            lblSifreTekrar.Size = new Size(60, 15);
            lblSifreTekrar.TabIndex = 6;
            lblSifreTekrar.Text = "Şifre tekrar:";
            //
            // txtSifreTekrar
            //
            txtSifreTekrar.Location = new Point(130, 125);
            txtSifreTekrar.Name = "txtSifreTekrar";
            txtSifreTekrar.Size = new Size(240, 23);
            txtSifreTekrar.TabIndex = 7;
            txtSifreTekrar.UseSystemPasswordChar = true;
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(130, 163);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(115, 30);
            btnKaydet.TabIndex = 8;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += BtnKaydet_Click;
            //
            // btnKapat
            //
            btnKapat.DialogResult = DialogResult.Cancel;
            btnKapat.Location = new Point(255, 163);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(115, 30);
            btnKapat.TabIndex = 9;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            //
            // lblMesaj
            //
            lblMesaj.AutoSize = true;
            lblMesaj.Location = new Point(20, 215);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(60, 15);
            lblMesaj.TabIndex = 10;
            lblMesaj.Text = "Şifre en az 6 karakter olmalı.";
            //
            // KayitFormu
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 260);
            Controls.Add(lblMesaj);
            Controls.Add(btnKapat);
            Controls.Add(btnKaydet);
            Controls.Add(txtSifreTekrar);
            Controls.Add(lblSifreTekrar);
            Controls.Add(txtSifre);
            Controls.Add(lblSifre);
            Controls.Add(txtAdSoyad);
            Controls.Add(lblAdSoyad);
            Controls.Add(txtOgrenciNo);
            Controls.Add(lblOgrenciNo);
            AcceptButton = btnKaydet;
            CancelButton = btnKapat;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "KayitFormu";
            Text = "Öğrenci Kaydı";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOgrenciNo;
        private TextBox txtOgrenciNo;
        private Label lblAdSoyad;
        private TextBox txtAdSoyad;
        private Label lblSifre;
        private TextBox txtSifre;
        private Label lblSifreTekrar;
        private TextBox txtSifreTekrar;
        private Button btnKaydet;
        private Button btnKapat;
        private Label lblMesaj;
    }
}
