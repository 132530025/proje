using System;
using System.Windows.Forms;
using Danismanlik.BLL;
using Danismanlik.Entities;

namespace Danismanlik.UI;

// Danışman ekleme ve pasife alma penceresi
public partial class DanismanListesiFormu : Form
{
    private readonly KullaniciServisi _servis = new();
    private readonly Danisman _danisman; // Giriş yapan danışman

    public DanismanListesiFormu(Danisman danisman)
    {
        InitializeComponent();
        _danisman = danisman;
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
            string sonuc = _servis.DanismanPasifeAl(_danisman, secili);
            if (sonuc != "")
            {
                lblMesaj.Text = sonuc;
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
