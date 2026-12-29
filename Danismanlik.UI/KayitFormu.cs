using System;
using System.Windows.Forms;
using Danismanlik.BLL;

namespace Danismanlik.UI;

public partial class KayitFormu : Form
{
    private readonly KullaniciServisi _servis;

    public KayitFormu(KullaniciServisi servis)
    {
        InitializeComponent();
        _servis = servis;
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            string sonuc = _servis.OgrenciKaydet(txtOgrenciNo.Text, txtAdSoyad.Text, txtSifre.Text, txtSifreTekrar.Text);
            if (sonuc != "")
            {
                lblMesaj.Text = sonuc;
                return;
            }

            lblMesaj.Text = "Kayıt tamam. Pencereyi kapatıp giriş yapabilirsiniz.";
            txtSifre.Clear();
            txtSifreTekrar.Clear();
            btnKaydet.Enabled = false;
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }
}
