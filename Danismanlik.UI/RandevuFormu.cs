using System;
using System.Windows.Forms;
using Danismanlik.BLL;
using Danismanlik.Entities;

namespace Danismanlik.UI;

public partial class RandevuFormu : Form
{
    private readonly RandevuServisi _servis = new();

    public RandevuFormu()
    {
        InitializeComponent();

        cmbDanisman.DisplayMember = nameof(Danisman.AdSoyad);
        cmbDanisman.DataSource = _servis.DanismanlariGetir();

        cmbTur.DisplayMember = nameof(GorusmeTuru.Ad);
        cmbTur.DataSource = _servis.TurleriGetir();

        // Varsayılan olarak yarın saat 10:00
        dtpTarih.Value = DateTime.Today.AddDays(1);
        dtpSaat.Value = DateTime.Today.AddHours(10);

        TurAciklamasiniGoster();
    }

    private void CmbTur_SelectedIndexChanged(object? sender, EventArgs e)
    {
        TurAciklamasiniGoster();
    }

    private void TurAciklamasiniGoster()
    {
        if (cmbTur.SelectedItem is GorusmeTuru tur)
            lblTurAciklama.Text = tur.Aciklama();
    }

    private void BtnOlustur_Click(object? sender, EventArgs e)
    {
        if (cmbDanisman.SelectedItem is not Danisman danisman)
        {
            lblMesaj.Text = "Önce bir danışman seçin.";
            return;
        }

        if (cmbTur.SelectedItem is not GorusmeTuru tur)
        {
            lblMesaj.Text = "Görüşme türünü seçin.";
            return;
        }

        // Tarihi bir kutudan, saati diğer kutudan alıyoruz.
        DateTime saat = dtpSaat.Value;
        DateTime baslangic = dtpTarih.Value.Date.AddHours(saat.Hour).AddMinutes(saat.Minute);

        string sonuc = _servis.Olustur(danisman, txtOgrenciNo.Text, tur, baslangic, txtKonu.Text);
        if (sonuc != "")
        {
            lblMesaj.Text = sonuc;
            return;
        }

        lblMesaj.Text = "Randevu oluşturuldu.";
        txtOgrenciNo.Clear();
        txtKonu.Clear();
        ListeyiGoster();
    }

    private void ListeyiGoster()
    {
        dgvRandevular.Rows.Clear();
        foreach (Randevu r in _servis.RandevulariGetir())
        {
            dgvRandevular.Rows.Add(r.Id, r.Danisman.AdSoyad, r.OgrenciNo, r.Tur.Ad,
                r.Baslangic.ToString("dd.MM.yyyy HH:mm"), r.Bitis.ToString("HH:mm"), r.Durum, r.Konu);
        }
    }
}
