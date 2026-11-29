using System.Text;
using System.Text.Json;

namespace NotepadApp;

internal sealed partial class NotDefteriFormu : Form
{
    private readonly NotDeposu depo;
    private List<Not> notlar = [];
    private Not? seciliNot;
    private bool listeGuncelleniyor;
    private bool dosyaYuklendi;

    public NotDefteriFormu(NotDeposu depo)
    {
        this.depo = depo;
        ArayuzuOlustur();
        notListesi.SelectedIndexChanged += (_, _) => NotSec();
        Shown += (_, _) => DosyadanYukle();
        DugmeleriGuncelle();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!TaslagiBirak())
        {
            e.Cancel = true;
        }

        base.OnFormClosing(e);
    }

    private void DosyadanYukle()
    {
        if (!TaslagiBirak())
        {
            return;
        }

        try
        {
            notlar = depo.Yukle();
            dosyaYuklendi = true;
            NotlariGoster(notlar.MaxBy(not => not.DuzenlenmeTarihi));
            DurumGoster(notlar.Count == 0 ? "Henüz kayıtlı not yok." : "Notlar yüklendi.");
        }
        catch (Exception hata) when (
            hata is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            dosyaYuklendi = false;
            DugmeleriGuncelle();
            DurumGoster("Yükleme başarısız. Dosyayı kontrol edip yeniden yükleyin.");
            HataGoster("Not dosyası yüklenemedi. Kayıt yapabilmek için dosyayı kontrol edip " +
                       "Dosya → Dosyadan Yükle seçeneğini kullanın.", hata);
        }
    }

    private void YeniNot()
    {
        if (TaslagiBirak())
        {
            SecimiAyarla(null);
            EditoruDoldur(null);
            baslikKutusu.Focus();
            DurumGoster("Yeni not");
        }
    }

    private void NotSec()
    {
        if (listeGuncelleniyor)
        {
            return;
        }

        if (!TaslagiBirak())
        {
            SecimiAyarla(seciliNot);
            return;
        }

        EditoruDoldur(notListesi.SelectedItem as Not);
        DurumGoster(seciliNot is null ? "Yeni not" : "Not seçildi.");
    }

    private void NotKaydet()
    {
        if (!dosyaYuklendi)
        {
            return;
        }

        string baslik = baslikKutusu.Text.Trim();
        if (string.IsNullOrWhiteSpace(baslik) || string.IsNullOrWhiteSpace(icerikKutusu.Text))
        {
            MessageBox.Show(this, "Başlık ve içerik alanlarını doldurun.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            (baslik.Length == 0 ? baslikKutusu : icerikKutusu).Focus();
            return;
        }

        if (seciliNot is not null && !EditorDegisti())
        {
            DurumGoster("Not zaten güncel.");
            return;
        }

        DateTimeOffset simdi = DateTimeOffset.UtcNow;
        DateTimeOffset oncekiDuzenleme = seciliNot?.DuzenlenmeTarihi ?? simdi;
        Not kayit = new()
        {
            Kimlik = seciliNot?.Kimlik ?? Guid.NewGuid(),
            Baslik = baslik,
            Icerik = icerikKutusu.Text,
            OlusturulmaTarihi = seciliNot?.OlusturulmaTarihi ?? simdi,
            DuzenlenmeTarihi = simdi < oncekiDuzenleme ? oncekiDuzenleme : simdi
        };

        List<Not> yeniNotlar = seciliNot is null
            ? [.. notlar, kayit]
            : notlar.Select(not => not.Kimlik == kayit.Kimlik ? kayit : not).ToList();

        if (DegisiklikleriYaz(yeniNotlar, kayit))
        {
            DurumGoster("Not kaydedildi.");
        }
    }

    private void NotSil()
    {
        if (!dosyaYuklendi || seciliNot is null)
        {
            return;
        }

        DialogResult cevap = MessageBox.Show(this, $"“{seciliNot.Baslik}” silinsin mi?", Text,
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

        if (cevap == DialogResult.Yes &&
            DegisiklikleriYaz(notlar.Where(not => not.Kimlik != seciliNot.Kimlik).ToList(), null))
        {
            DurumGoster("Not silindi.");
        }
    }

    private void MetinOlarakAktar()
    {
        if (seciliNot is not Not not)
        {
            return;
        }

        if (EditorDegisti())
        {
            MessageBox.Show(this, "Dışa aktarmadan önce değişiklikleri kaydedin.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using SaveFileDialog secici = new()
        {
            Title = "Notu dışa aktar",
            Filter = "Metin dosyası (*.txt)|*.txt",
            DefaultExt = "txt",
            FileName = "not.txt",
            AddExtension = true
        };

        if (secici.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        if (!string.Equals(Path.GetExtension(secici.FileName), ".txt", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(this, "Dosya adı .txt ile bitmelidir.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            string satirSonu = Environment.NewLine;
            File.WriteAllText(secici.FileName, $"{not.Baslik}{satirSonu}{satirSonu}{not.Icerik}", Encoding.UTF8);
            DurumGoster("Not dışa aktarıldı.");
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            HataGoster("Not dışa aktarılamadı.", hata);
        }
    }

    private bool DegisiklikleriYaz(List<Not> yeniNotlar, Not? yeniSecim)
    {
        try
        {
            depo.Kaydet(yeniNotlar);
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            HataGoster("Değişiklikler kaydedilemedi.", hata);
            return false;
        }

        notlar = yeniNotlar;
        NotlariGoster(yeniSecim);
        return true;
    }

    private void NotlariGoster(Not? secim)
    {
        listeGuncelleniyor = true;
        notListesi.BeginUpdate();

        try
        {
            notListesi.Items.Clear();
            notListesi.Items.AddRange(notlar.OrderByDescending(not => not.DuzenlenmeTarihi).ToArray());
            notListesi.SelectedItem = secim;
        }
        finally
        {
            notListesi.EndUpdate();
            listeGuncelleniyor = false;
        }

        EditoruDoldur(secim);
    }

    private void SecimiAyarla(Not? secim)
    {
        listeGuncelleniyor = true;

        try
        {
            notListesi.SelectedItem = secim;
        }
        finally
        {
            listeGuncelleniyor = false;
        }
    }

    private void EditoruDoldur(Not? not)
    {
        seciliNot = not;
        baslikKutusu.Text = not?.Baslik ?? "";
        icerikKutusu.Text = not?.Icerik.ReplaceLineEndings() ?? "";
        tarihEtiketi.Text = not is null
            ? ""
            : $"Oluşturuldu  {not.OlusturulmaTarihi.ToLocalTime():dd.MM.yyyy HH:mm}\n" +
              $"Düzenlendi   {not.DuzenlenmeTarihi.ToLocalTime():dd.MM.yyyy HH:mm}";
        DugmeleriGuncelle();
    }

    private void DugmeleriGuncelle()
    {
        kaydetDugmesi.Enabled = kaydetMenusu.Enabled = dosyaYuklendi;
        silDugmesi.Enabled = dosyaYuklendi && seciliNot is not null;
        aktarDugmesi.Enabled = aktarMenusu.Enabled = seciliNot is not null;
    }

    private bool EditorDegisti()
    {
        return baslikKutusu.Text != (seciliNot?.Baslik ?? "") ||
               icerikKutusu.Text != (seciliNot?.Icerik.ReplaceLineEndings() ?? "");
    }

    private bool TaslagiBirak()
    {
        return !EditorDegisti() || MessageBox.Show(this, "Kaydedilmemiş değişiklikler silinsin mi?", Text,
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }

    private void DurumGoster(string mesaj)
    {
        durumEtiketi.Text = $"{notlar.Count} not  •  {mesaj}";
    }

    private void HataGoster(string mesaj, Exception hata)
    {
        MessageBox.Show(this, $"{mesaj}\n\n{hata.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
