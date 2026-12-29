using System;
using System.Windows.Forms;
using Danismanlik.BLL;
using Danismanlik.Entities;

namespace Danismanlik.UI;

public partial class GirisFormu : Form
{
    private readonly KullaniciServisi _servis = new();

    public GirisFormu()
    {
        InitializeComponent();
        DanismanlariYukle();
    }

    private void DanismanlariYukle()
    {
        try
        {
            cmbDanisman.DataSource = _servis.AktifDanismanlariGetir();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }

    // Öğrenci numarasını yazar, danışman adını listeden seçer.
    private void Rol_Degisti(object? sender, EventArgs e)
    {
        bool ogrenci = rdoOgrenci.Checked;
        lblOgrenciNo.Visible = ogrenci;
        txtOgrenciNo.Visible = ogrenci;
        btnKayit.Visible = ogrenci;
        lblDanisman.Visible = !ogrenci;
        cmbDanisman.Visible = !ogrenci;

        txtSifre.Clear();
        lblMesaj.Text = "Öğrenci ya da danışman olarak giriş yapın.";

        // Program açılırken sunucuya ulaşılamadıysa liste boş kalır, yeniden deniyoruz.
        if (!ogrenci && cmbDanisman.Items.Count == 0)
            DanismanlariYukle();
    }

    private void BtnGiris_Click(object? sender, EventArgs e)
    {
        try
        {
            if (rdoOgrenci.Checked)
                OgrenciGirisi();
            else
                DanismanGirisi();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Getir(hata);
        }
    }

    private void OgrenciGirisi()
    {
        Ogrenci? ogrenci = _servis.OgrenciGiris(txtOgrenciNo.Text, txtSifre.Text);
        if (ogrenci == null)
        {
            lblMesaj.Text = "Öğrenci numarası veya şifre yanlış.";
            return;
        }

        EkraniAc(new OgrenciFormu(ogrenci));
    }

    private void DanismanGirisi()
    {
        if (cmbDanisman.SelectedItem is not Danisman secili)
        {
            lblMesaj.Text = "Önce listeden adınızı seçin.";
            return;
        }

        Danisman? danisman = _servis.DanismanGiris(secili, txtSifre.Text);
        if (danisman == null)
        {
            lblMesaj.Text = "Şifre yanlış.";
            return;
        }

        EkraniAc(new DanismanFormu(danisman));
    }

    // Kullanıcı ekranını kapatınca giriş ekranı geri gelir.
    private void EkraniAc(Form ekran)
    {
        txtSifre.Clear();
        lblMesaj.Text = "Çıkış yapıldı.";

        Hide();
        using (ekran)
        {
            ekran.ShowDialog();
        }
        Show();

        // Danışman eklenmiş veya pasife alınmış olabilir.
        DanismanlariYukle();
    }

    private void BtnKayit_Click(object? sender, EventArgs e)
    {
        using var pencere = new KayitFormu(_servis);
        pencere.ShowDialog(this);
    }
}
