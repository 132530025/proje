#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace Danismanlik.UI
{
    partial class GirisFormu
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
            rdoOgrenci = new RadioButton();
            rdoDanisman = new RadioButton();
            lblOgrenciNo = new Label();
            txtOgrenciNo = new TextBox();
            lblDanisman = new Label();
            cmbDanisman = new ComboBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            btnGiris = new Button();
            btnKayit = new Button();
            lblMesaj = new Label();
            SuspendLayout();
            //
            // rdoOgrenci
            //
            rdoOgrenci.AutoSize = true;
            rdoOgrenci.Checked = true;
            rdoOgrenci.Location = new Point(130, 20);
            rdoOgrenci.Name = "rdoOgrenci";
            rdoOgrenci.Size = new Size(75, 19);
            rdoOgrenci.TabIndex = 0;
            rdoOgrenci.TabStop = true;
            rdoOgrenci.Text = "Öğrenci";
            rdoOgrenci.CheckedChanged += Rol_Degisti;
            //
            // rdoDanisman
            //
            rdoDanisman.AutoSize = true;
            rdoDanisman.Location = new Point(220, 20);
            rdoDanisman.Name = "rdoDanisman";
            rdoDanisman.Size = new Size(80, 19);
            rdoDanisman.TabIndex = 1;
            rdoDanisman.Text = "Danışman";
            //
            // lblOgrenciNo
            //
            lblOgrenciNo.AutoSize = true;
            lblOgrenciNo.Location = new Point(20, 58);
            lblOgrenciNo.Name = "lblOgrenciNo";
            lblOgrenciNo.Size = new Size(60, 15);
            lblOgrenciNo.TabIndex = 2;
            lblOgrenciNo.Text = "Öğrenci no:";
            //
            // txtOgrenciNo
            //
            txtOgrenciNo.Location = new Point(130, 55);
            txtOgrenciNo.MaxLength = 9;
            txtOgrenciNo.Name = "txtOgrenciNo";
            txtOgrenciNo.Size = new Size(240, 23);
            txtOgrenciNo.TabIndex = 3;
            //
            // lblDanisman
            //
            lblDanisman.AutoSize = true;
            lblDanisman.Location = new Point(20, 58);
            lblDanisman.Name = "lblDanisman";
            lblDanisman.Size = new Size(60, 15);
            lblDanisman.TabIndex = 4;
            lblDanisman.Text = "Danışman:";
            lblDanisman.Visible = false;
            //
            // cmbDanisman
            //
            cmbDanisman.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDanisman.Location = new Point(130, 55);
            cmbDanisman.Name = "cmbDanisman";
            cmbDanisman.Size = new Size(240, 23);
            cmbDanisman.TabIndex = 5;
            cmbDanisman.Visible = false;
            //
            // lblSifre
            //
            lblSifre.AutoSize = true;
            lblSifre.Location = new Point(20, 93);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(60, 15);
            lblSifre.TabIndex = 6;
            lblSifre.Text = "Şifre:";
            //
            // txtSifre
            //
            txtSifre.Location = new Point(130, 90);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(240, 23);
            txtSifre.TabIndex = 7;
            txtSifre.UseSystemPasswordChar = true;
            //
            // btnGiris
            //
            btnGiris.Location = new Point(130, 128);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(115, 30);
            btnGiris.TabIndex = 8;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = true;
            btnGiris.Click += BtnGiris_Click;
            //
            // btnKayit
            //
            btnKayit.Location = new Point(255, 128);
            btnKayit.Name = "btnKayit";
            btnKayit.Size = new Size(115, 30);
            btnKayit.TabIndex = 9;
            btnKayit.Text = "Kayıt Ol...";
            btnKayit.UseVisualStyleBackColor = true;
            btnKayit.Click += BtnKayit_Click;
            //
            // lblMesaj
            //
            lblMesaj.AutoSize = true;
            lblMesaj.Location = new Point(20, 180);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(60, 15);
            lblMesaj.TabIndex = 10;
            lblMesaj.Text = "Öğrenci ya da danışman olarak giriş yapın.";
            //
            // GirisFormu
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 225);
            Controls.Add(lblMesaj);
            Controls.Add(btnKayit);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(lblSifre);
            Controls.Add(cmbDanisman);
            Controls.Add(lblDanisman);
            Controls.Add(txtOgrenciNo);
            Controls.Add(lblOgrenciNo);
            Controls.Add(rdoDanisman);
            Controls.Add(rdoOgrenci);
            AcceptButton = btnGiris;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Name = "GirisFormu";
            Text = "Akademik Danışmanlık Randevuları";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rdoOgrenci;
        private RadioButton rdoDanisman;
        private Label lblOgrenciNo;
        private TextBox txtOgrenciNo;
        private Label lblDanisman;
        private ComboBox cmbDanisman;
        private Label lblSifre;
        private TextBox txtSifre;
        private Button btnGiris;
        private Button btnKayit;
        private Label lblMesaj;
    }
}
