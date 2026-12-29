using System;
using System.Windows.Forms;
using Danismanlik.BLL;
using Danismanlik.Entities;

namespace Danismanlik.UI;

public partial class DanismanFormu : Form
{
    // Ana formla aynı servisi kullanıyoruz, böylece eklenen danışman ana formda da görünür.
    private readonly RandevuServisi _servis;

    public DanismanFormu(RandevuServisi servis)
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
            lblMesaj.Text = RandevuServisi.HataAciklamasi(hata);
        }
    }

    private void BtnEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!_servis.DanismanEkle(txtAd.Text))
            {
                lblMesaj.Text = "Ad boş olamaz veya bu danışman zaten kayıtlı.";
                txtAd.Focus();
                return;
            }

            lblMesaj.Text = "Danışman eklendi.";
            txtAd.Clear();
            ListeyiGoster();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = RandevuServisi.HataAciklamasi(hata);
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
            lblMesaj.Text = RandevuServisi.HataAciklamasi(hata);
        }
    }
}
