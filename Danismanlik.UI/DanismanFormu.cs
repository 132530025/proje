using System;
using System.Windows.Forms;
using Danismanlik.BLL;
using Danismanlik.Entities;

namespace Danismanlik.UI;

public partial class DanismanFormu : Form
{
    // Ana formla aynı servisi kullanıyoruz, böylece eklenen danışman ana formda da görünür.
    private readonly KullaniciServisi _servis;

    public DanismanFormu(KullaniciServisi servis)
    {
        InitializeComponent();
        _servis = servis;
        ListeyiGoster();
    }

    private void ListeyiGoster()
    {
        lstDanismanlar.Items.Clear();
        try
        {
            foreach (Danisman d in _servis.DanismanlariGetir())
                lstDanismanlar.Items.Add(d);
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }

    private void BtnEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            string sonuc = _servis.DanismanEkle(txtAd.Text, txtSifre.Text);
            if (sonuc != "")
            {
                lblMesaj.Text = sonuc;
                return;
            }

            lblMesaj.Text = "Danışman eklendi.";
            txtAd.Clear();
            txtSifre.Clear();
            ListeyiGoster();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }

    private void BtnPasifeAl_Click(object? sender, EventArgs e)
    {
        if (lstDanismanlar.SelectedItem is not Danisman secili)
        {
            lblMesaj.Text = "Önce listeden bir danışman seçin.";
            return;
        }

        try
        {
            if (!_servis.DanismanPasifeAl(secili))
            {
                lblMesaj.Text = "Bu danışman zaten pasif.";
                return;
            }

            lblMesaj.Text = "Danışman pasife alındı.";
            ListeyiGoster();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }
}
