using System;
using System.Windows.Forms;
using Danismanlik.BLL;
using Danismanlik.Entities;

namespace Danismanlik.UI;

public partial class RandevuFormu : Form
{
    private readonly RandevuServisi _servis = new();
    private readonly KullaniciServisi _kullaniciServisi = new();

    public RandevuFormu()
    {
        InitializeComponent();

        cmbTur.DisplayMember = nameof(GorusmeTuru.Ad);
        cmbTur.DataSource = _servis.TurleriGetir();

        // Varsayılan olarak yarın saat 10:00
        dtpTarih.Value = DateTime.Today.AddDays(1);
        dtpSaat.Value = DateTime.Today.AddHours(10);

        TurAciklamasiniGoster();
        DanismanlariYukle();
        cmbFiltreDurum.SelectedIndex = 0;
    }

    private void DanismanlariYukle()
    {
        try
        {
            // Randevu verirken sadece aktif danışmanlar
            cmbDanisman.DisplayMember = nameof(Danisman.AdSoyad);
            cmbDanisman.DataSource = _kullaniciServisi.AktifDanismanlariGetir();

            // Filtrede hepsi, ilk seçenek "Tümü"
            cmbFiltreDanisman.Items.Clear();
            cmbFiltreDanisman.Items.Add("Tümü");
            foreach (Danisman d in _kullaniciServisi.DanismanlariGetir())
                cmbFiltreDanisman.Items.Add(d);
            cmbFiltreDanisman.SelectedIndex = 0;
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }

    private void BtnDanismanlar_Click(object? sender, EventArgs e)
    {
        using var pencere = new DanismanFormu(_kullaniciServisi);
        pencere.ShowDialog(this);

        // Pencere kapanınca eklenen veya pasife alınan danışmanlar görünsün
        DanismanlariYukle();
    }

    private void Filtre_Degisti(object? sender, EventArgs e)
    {
        ListeyiGoster();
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

        try
        {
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
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }

    private void ListeyiGoster()
    {
        dgvRandevular.Rows.Clear();

        try
        {
            // "Tümü" seçiliyse SelectedItem bir Danisman değildir, o zaman null olur.
            Danisman? filtreDanisman = cmbFiltreDanisman.SelectedItem as Danisman;
            string filtreDurum = cmbFiltreDurum.Text;
            if (filtreDurum == "")
                filtreDurum = "Tümü";

            foreach (Randevu r in _servis.Ara(filtreDanisman, filtreDurum, txtAra.Text))
            {
                int satir = dgvRandevular.Rows.Add(r.Id, r.Danisman.AdSoyad, r.OgrenciNo, r.Tur.Ad,
                    r.Baslangic.ToString("dd.MM.yyyy HH:mm"), r.Bitis.ToString("HH:mm"), r.Durum, r.Konu);

                // Satıra randevu nesnesini de bağlıyoruz, düğmelerde seçili randevuyu buradan alacağız.
                dgvRandevular.Rows[satir].Tag = r;
            }
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }

    private Randevu? SeciliRandevu()
    {
        if (dgvRandevular.CurrentRow == null)
            return null;

        return dgvRandevular.CurrentRow.Tag as Randevu;
    }

    private void BtnOnayla_Click(object? sender, EventArgs e)
    {
        Randevu? secili = SeciliRandevu();
        if (secili == null)
        {
            lblMesaj.Text = "Önce listeden bir randevu seçin.";
            return;
        }

        try
        {
            if (!_servis.Onayla(secili))
            {
                lblMesaj.Text = "Sadece bekleyen randevu onaylanabilir.";
                return;
            }

            lblMesaj.Text = "Randevu onaylandı.";
            ListeyiGoster();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }

    private void BtnTamamla_Click(object? sender, EventArgs e)
    {
        Randevu? secili = SeciliRandevu();
        if (secili == null)
        {
            lblMesaj.Text = "Önce listeden bir randevu seçin.";
            return;
        }

        try
        {
            if (!_servis.Tamamla(secili, txtNot.Text))
            {
                lblMesaj.Text = "Randevu onaylı olmalı ve görüşme notu boş olmamalı.";
                return;
            }

            lblMesaj.Text = "Randevu tamamlandı.";
            txtNot.Clear();
            ListeyiGoster();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }

    private void BtnIptal_Click(object? sender, EventArgs e)
    {
        Randevu? secili = SeciliRandevu();
        if (secili == null)
        {
            lblMesaj.Text = "Önce listeden bir randevu seçin.";
            return;
        }

        try
        {
            if (!_servis.IptalEt(secili))
            {
                lblMesaj.Text = "Tamamlanmış veya iptal edilmiş randevu iptal edilemez.";
                return;
            }

            lblMesaj.Text = "Randevu iptal edildi.";
            ListeyiGoster();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }
}
