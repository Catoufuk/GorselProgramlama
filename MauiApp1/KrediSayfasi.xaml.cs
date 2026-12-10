
using System.Globalization;

namespace MauiApp1;

/// <summary>
/// Kredi türü, tutar, faiz oranı ve vadeye göre taksit ve toplam ödeme hesaplayan sayfa.
/// </summary>
public partial class KrediSayfasi : ContentPage
{
    public KrediSayfasi()
    {
        InitializeComponent();
        KrediTuruPicker.SelectedIndex = 0;
    }

    /// 
    /// Vade slider'ı kaydırıldığında seçilen ay değerini etikette günceller.
    /// 
    private void OnVadeSliderValueChanged(object? sender, ValueChangedEventArgs e)
    {
        int vadeAy = (int)Math.Round(e.NewValue);
        VadeDegerLabel.Text = $"{vadeAy} Ay";
    }

    /// <summary>
    /// Girdileri doğrular, vergi oranlarını uygular ve kredi taksitini hesaplar.
    /// </summary>
    private async void OnHesaplaClicked(object? sender, EventArgs e)
    {
        if (KrediTuruPicker.SelectedItem is not string secilenKredi || string.IsNullOrWhiteSpace(secilenKredi))
        {
            await DisplayAlertAsync("Eksik Bilgi", "Lütfen bir kredi türü seçiniz.", "Tamam");
            return;
        }

        bool tutarGecerli = TryParsePozitifDouble(TutarEntry.Text, out double tutar);
        bool faizGecerli = TryParsePozitifDouble(FaizOraniEntry.Text, out double yillikFaiz);

        if (!tutarGecerli)
        {
            await DisplayAlertAsync("Hatalı Giriş", "Lütfen geçerli ve sıfırdan büyük bir kredi tutarı giriniz.", "Tamam");
            return;
        }

        if (!faizGecerli)
        {
            await DisplayAlertAsync("Hatalı Giriş", "Lütfen geçerli ve sıfırdan büyük bir faiz oranı (%) giriniz.", "Tamam");
            return;
        }

        int vade = (int)Math.Round(VadeSlider.Value);
        if (vade <= 0)
        {
            await DisplayAlertAsync("Hatalı Giriş", "Vade süresi en az 1 ay olmalıdır.", "Tamam");
            return;
        }

        // Kredi türüne göre KKDF ve BSMV oranları
        (double kkdf, double bsmv) = GetVergiOranlari(secilenKredi);

        // Yıllık faiz oranından aylık oran
        double oran = yillikFaiz / 12.0;

        // Kredi taksit ve toplam ödeme formülleri
        double brutFaiz = ((oran + (oran * bsmv) + (oran * kkdf)) / 100.0);
        double carpan = Math.Pow(1.0 + brutFaiz, vade);
        double taksit = ((carpan * brutFaiz) / (carpan - 1.0)) * tutar;
        double toplam = taksit * vade;

        SonucLabel.Text =
            $"Kredi Türü: {secilenKredi}\n" +
            $"Vade: {vade} Ay (KKDF: %{kkdf * 100:0.##}, BSMV: %{bsmv * 100:0.##})\n" +
            $"Aylık Taksit: {taksit:N2} TL\n" +
            $"Toplam Ödeme: {toplam:N2} TL";
    }

    /// <summary>
    /// Virgül ve nokta ayrımını destekleyerek pozitif double değer okur.
    /// </summary>
    private static bool TryParsePozitifDouble(string? input, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(input))
            return false;

        string normalized = input.Trim().Replace(',', '.');
        return double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out value) && value > 0;
    }

    /// <summary>
    /// Seçilen kredi türüne göre KKDF ve BSMV katsayılarını döndürür.
    /// </summary>
    private static (double kkdf, double bsmv) GetVergiOranlari(string krediTuru)
    {
        return krediTuru switch
        {
            "İhtiyaç Kredisi" => (0.15, 0.10),
            "Konut Kredisi" => (0.0, 0.0),
            "Taşıt Kredisi" => (0.15, 0.05),
            "Ticari Kredisi" => (0.0, 0.05),
            _ => (0.0, 0.0)
        };
    }
}