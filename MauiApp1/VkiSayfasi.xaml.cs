namespace MauiApp1;

/// <summary>
/// Kilo ve boy slider değerlerine göre anlık VKİ hesaplayan ve kategori belirleyen sayfa.
/// </summary>
public partial class VkiSayfasi : ContentPage
{
    public VkiSayfasi()
    {
        InitializeComponent();
        VkiHesaplaVeGuncelle(); // Sayfa açıldığında başlangıç değerleriyle hesapla
    }

    /// <summary>
    /// Kilo veya boy slider değeri değiştiğinde tetiklenir.
    /// </summary>
    private void OnVkiDegerDegisti(object sender, ValueChangedEventArgs e)
    {
        VkiHesaplaVeGuncelle();
    }

    /// <summary>
    /// Etiketleri günceller, VKİ formülünü uygular ve kategori metnini yazar.
    /// </summary>
    private void VkiHesaplaVeGuncelle()
    {
        double kilo = Math.Round(KiloSlider.Value, 1);
        double boyCm = Math.Round(BoySlider.Value, 1);

        KiloDegerLabel.Text = $"{kilo:0.#} kg";
        BoyDegerLabel.Text = $"{boyCm:0.#} cm";

        // Hatalı/sıfır girişlere karşı güvenlik kontrolü
        if (kilo <= 0 || boyCm <= 0)
        {
            VkiDegerLabel.Text = "VKİ: -";
            VkiDurumLabel.Text = "Lütfen geçerli kilo ve boy değerleri seçiniz.";
            return;
        }

        double boyMetre = boyCm / 100.0;
        double vki = kilo / (boyMetre * boyMetre);

        VkiDegerLabel.Text = $"VKİ: {vki:0.00}";
        VkiDurumLabel.Text = $"Durum: {GetVkiKategori(vki)}";
    }

    /// <summary>
    /// Ödev tablosuna göre VKİ aralığını kategoriye çevirir.
    /// </summary>
    private static string GetVkiKategori(double vki)
    {
        if (vki < 16.0)
            return "İleri Düzeyde Zayıf";
        if (vki < 17.0)
            return "Orta Düzeyde Zayıf";
        if (vki < 18.5)
            return "Hafif Düzeyde Zayıf";
        if (vki < 25.0)
            return "Normal Kilolu";
        if (vki < 30.0)
            return "Hafif Şiman / Fazla Kilolu";
        if (vki < 35.0)
            return "1. Derecede Obez";
        if (vki < 40.0)
            return "2. Derecede Obez";

        return "3. Derecede Obez / Morbid Obez";
    }
}