using System;
using System.Windows.Forms;
using Danismanlik.BLL;
using Danismanlik.Entities;

namespace Danismanlik.UI;

// Danışmanın uygun saatlerini girdiği ve randevularını yönettiği ekran
public partial class DanismanFormu : Form
{
    private readonly RandevuServisi _servis = new();
    private readonly Danisman _danisman;

    public DanismanFormu(Danisman danisman)
    {
        InitializeComponent();
        _danisman = danisman;
        lblKullanici.Text = danisman.Tanitim();

        // Varsayılan olarak yarın saat 10:00
        dtpTarih.Value = DateTime.Today.AddDays(1);
        dtpSaat.Value = DateTime.Today.AddHours(10);

        SaatleriGoster();
        cmbFiltreDurum.SelectedIndex = 0; // "Tümü" seçilince liste de dolar.
    }

    private void SaatleriGoster()
    {
        lstSaatler.Items.Clear();

        try
        {
            foreach (MusaitSaat s in _servis.SaatleriGetir(_danisman))
                lstSaatler.Items.Add(s);
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }

    private void BtnSaatEkle_Click(object? sender, EventArgs e)
    {
        // Tarihi bir kutudan, saati diğer kutudan alıyoruz.
        DateTime saat = dtpSaat.Value;
        DateTime baslangic = dtpTarih.Value.Date.AddHours(saat.Hour).AddMinutes(saat.Minute);

        try
        {
            string sonuc = _servis.SaatEkle(_danisman, baslangic);
            if (sonuc != "")
            {
                lblMesaj.Text = sonuc;
                return;
            }

            lblMesaj.Text = baslangic.ToString("dd.MM.yyyy HH:mm") + " saati eklendi.";
            SaatleriGoster();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }

    private void BtnSaatKaldir_Click(object? sender, EventArgs e)
    {
        if (lstSaatler.SelectedItem is not MusaitSaat secili)
        {
            lblMesaj.Text = "Önce listeden bir saat seçin.";
            return;
        }

        try
        {
            string sonuc = _servis.SaatKaldir(_danisman, secili);
            lblMesaj.Text = sonuc != "" ? sonuc : "Saat kaldırıldı.";
            SaatleriGoster();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }

    private void Filtre_Degisti(object? sender, EventArgs e)
    {
        ListeyiGoster();
    }

    private void BtnYenile_Click(object? sender, EventArgs e)
    {
        lblMesaj.Text = "Liste yenilendi.";
        SaatleriGoster();
        ListeyiGoster();
    }

    private void ListeyiGoster()
    {
        // Liste yenilenince aynı randevu seçili kalsın.
        Randevu? secili = dgvRandevular.CurrentRow?.Tag as Randevu;
        bool bulundu = false;
        dgvRandevular.Rows.Clear();

        try
        {
            // Gün kutusu işaretli değilse bütün günler gelir.
            DateTime? gun = null;
            if (dtpFiltreTarih.Checked)
                gun = dtpFiltreTarih.Value;

            foreach (Randevu r in _servis.Ara(_danisman, cmbFiltreDurum.Text, txtAra.Text, gun))
            {
                int satir = dgvRandevular.Rows.Add(r.Id, r.Ogrenci.OgrenciNo, r.Ogrenci.AdSoyad, r.Tur.Ad,
                    r.Baslangic.ToString("dd.MM.yyyy HH:mm"), r.Bitis.ToString("HH:mm"), r.Durum, r.Konu, r.GorusmeNotu);

                // Satıra randevu nesnesini de bağlıyoruz, düğmelerde seçili randevuyu buradan alacağız.
                dgvRandevular.Rows[satir].Tag = r;

                if (secili != null && r.Id == secili.Id)
                {
                    dgvRandevular.CurrentCell = dgvRandevular.Rows[satir].Cells[0];
                    bulundu = true;
                }
            }

            // Seçili randevu artık listede yoksa seçim boş kalsın, düğmeler başka randevuyu değiştirmesin.
            if (!bulundu)
                dgvRandevular.CurrentCell = null;
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }

    // Seçim yoksa mesajı yazar ve null döner.
    private Randevu? SeciliRandevu()
    {
        Randevu? secili = dgvRandevular.CurrentRow?.Tag as Randevu;
        if (secili == null)
            lblMesaj.Text = "Önce listeden bir randevu seçin.";

        return secili;
    }

    private void BtnOnayla_Click(object? sender, EventArgs e)
    {
        Randevu? secili = SeciliRandevu();
        if (secili == null)
            return;

        try
        {
            if (!_servis.Onayla(_danisman, secili))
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
            return;

        try
        {
            if (!_servis.Tamamla(_danisman, secili, txtNot.Text))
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
            return;

        try
        {
            if (!_servis.IptalEt(_danisman, secili))
            {
                lblMesaj.Text = "Tamamlanmış veya iptal edilmiş randevu iptal edilemez.";
                return;
            }

            lblMesaj.Text = "Randevu iptal edildi, saat yeniden boşaldı.";
            SaatleriGoster();
            ListeyiGoster();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }

    private void BtnDanismanlar_Click(object? sender, EventArgs e)
    {
        using var pencere = new DanismanListesiFormu(_danisman);
        pencere.ShowDialog(this);
    }
}
