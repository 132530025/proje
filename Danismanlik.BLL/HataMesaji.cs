using System;
using Danismanlik.DAL;

namespace Danismanlik.BLL;

// Formlar veri katmanını bilmediği için hata mesajını buradan alır.
public static class HataMesaji
{
    public static string Getir(Exception hata)
    {
        return Veritabani.HataAciklamasi(hata);
    }
}
