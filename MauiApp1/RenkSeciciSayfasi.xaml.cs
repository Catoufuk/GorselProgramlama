namespace MauiApp1;

/// <summary>
/// RGB slider değerleriyle dinamik arka plan rengi ve #RRGGBB kodu üreten sayfa.
/// </summary>
public partial class RenkSeciciSayfasi : ContentPage
{
    private readonly Random _random = new();
    private string _aktifRenkKodu = "#000000";

    public RenkSeciciSayfasi()
    {
        InitializeComponent();
        RenkGuncelle();
    }

    /// <summary>
    /// RGB slider'larından biri değiştiğinde renk kodunu ve arka planı günceller.
    /// </summary>
    private void OnRenkSliderDegisti(object sender, ValueChangedEventArgs e)
    {
        RenkGuncelle();
    }

    /// <summary>
    /// 0-255 aralığında rastgele R, G, B değerleri üretir.
    /// </summary>
    private void OnRastgeleRenkClicked(object sender, EventArgs e)
    {
        RedSlider.Value = _random.Next(0, 256);
        GreenSlider.Value = _random.Next(0, 256);
        BlueSlider.Value = _random.Next(0, 256);
    }

    /// <summary>
    /// Üretilen #RRGGBB renk kodunu panoya kopyalar ve kullanıcıyı bilgilendirir.
    /// </summary>
    private async void OnKopyalaClicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_aktifRenkKodu))
            {
                await DisplayAlert("Uyarı", "Kopyalanacak geçerli bir renk kodu bulunamadı.", "Tamam");
                return;
            }

            await Clipboard.SetTextAsync(_aktifRenkKodu);
            await DisplayAlert("Kopyalandı", $"{_aktifRenkKodu}", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Pano işlemi sırasında hata oluştu: {ex.Message}", "Tamam");
        }
    }

    /// <summary>
    /// Slider değerlerini okuyup #RRGGBB formatını oluşturur ve sayfa arka planını değiştirir.
    /// </summary>
    private void RenkGuncelle()
    {
        int r = Math.Clamp((int)Math.Round(RedSlider.Value), 0, 255);
        int g = Math.Clamp((int)Math.Round(GreenSlider.Value), 0, 255);
        int b = Math.Clamp((int)Math.Round(BlueSlider.Value), 0, 255);

        RedDegerLabel.Text = r.ToString();
        GreenDegerLabel.Text = g.ToString();
        BlueDegerLabel.Text = b.ToString();

        _aktifRenkKodu = $"#{r:X2}{g:X2}{b:X2}";
        RenkKoduLabel.Text = _aktifRenkKodu;

        // Sayfa arka planını doğrudan RGB değerleriyle güncelle
        this.BackgroundColor = Color.FromRgb(r, g, b);
    }
}