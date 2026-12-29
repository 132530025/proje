using System;
using System.Windows.Forms;
using Danismanlik.BLL;
using Danismanlik.Entities;

namespace Danismanlik.UI;

// Öğrencinin boş saat seçip randevu aldığı ekran
public partial class OgrenciFormu : Form
{
    private readonly RandevuServisi _servis = new();
    private readonly KullaniciServisi _kullaniciServisi = new();
    private readonly Ogrenci _ogrenci;

    public OgrenciFormu(Ogrenci ogrenci)
    {
        InitializeComponent();
        _ogrenci = ogrenci;
        lblKullanici.Text = ogrenci.Tanitim();

        cmbTur.DisplayMember = nameof(GorusmeTuru.Ad);
        cmbTur.DataSource = _servis.TurleriGetir();

        DanismanlariYukle();
        cmbFiltreDurum.SelectedIndex = 0; // "Tümü" seçilince liste de dolar.
    }

    private void DanismanlariYukle()
    {
        try
        {
            // Danışman seçilince boş saatleri de gelir.
            cmbDanisman.DataSource = _kullaniciServisi.AktifDanismanlariGetir();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }

    private void CmbDanisman_SelectedIndexChanged(object? sender, EventArgs e)
    {
        SaatleriGoster();
    }

    private void SaatleriGoster()
    {
        if (cmbDanisman.SelectedItem is not Danisman danisman)
            return;

        try
        {
            MusaitSaat[] saatler = _servis.BosSaatleriGetir(danisman);
            cmbSaat.DataSource = saatler;
            lblSaatBilgi.Text = saatler.Length == 0 ? "Bu danışmanın boş saati yok." : saatler.Length + " boş saat var.";
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }

    private void CmbTur_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbTur.SelectedItem is GorusmeTuru tur)
            lblTurAciklama.Text = tur.Aciklama();
    }

    private void BtnAl_Click(object? sender, EventArgs e)
    {
        if (cmbSaat.SelectedItem is not MusaitSaat saat)
        {
            lblMesaj.Text = "Önce boş bir saat seçin.";
            return;
        }

        if (cmbTur.SelectedItem is not GorusmeTuru tur)
        {
            lblMesaj.Text = "Görüşme türünü seçin.";
            return;
        }

        try
        {
            string sonuc = _servis.RandevuAl(_ogrenci, saat, tur, txtKonu.Text);
            if (sonuc != "")
            {
                lblMesaj.Text = sonuc;
                return;
            }

            lblMesaj.Text = "Randevu alındı, danışmanın onayı bekleniyor.";
            txtKonu.Clear();
            SaatleriGoster();
            ListeyiGoster();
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
            foreach (Randevu r in _servis.Ara(_ogrenci, cmbFiltreDurum.Text))
            {
                int satir = dgvRandevular.Rows.Add(r.Id, r.Danisman.AdSoyad, r.Tur.Ad,
                    r.Baslangic.ToString("dd.MM.yyyy HH:mm"), r.Bitis.ToString("HH:mm"), r.Durum, r.Konu);

                // Satıra randevu nesnesini de bağlıyoruz, düğmede seçili randevuyu buradan alacağız.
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

    private void BtnIptal_Click(object? sender, EventArgs e)
    {
        if (dgvRandevular.CurrentRow?.Tag is not Randevu secili)
        {
            lblMesaj.Text = "Önce listeden bir randevu seçin.";
            return;
        }

        try
        {
            if (!_servis.IptalEt(_ogrenci, secili))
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
}
