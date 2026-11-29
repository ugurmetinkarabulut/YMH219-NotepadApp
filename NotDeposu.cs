using System.Text.Json;

namespace NotepadApp;

internal sealed class NotDeposu
{
    private static readonly JsonSerializerOptions JsonAyarlari = new() { WriteIndented = true };
    private readonly string dosyaYolu;

    public NotDeposu(string dosyaYolu)
    {
        this.dosyaYolu = Path.GetFullPath(dosyaYolu);
    }

    public List<Not> Yukle()
    {
        try
        {
            using FileStream dosya = File.OpenRead(dosyaYolu);
            List<Not>? notlar = JsonSerializer.Deserialize<List<Not>>(dosya, JsonAyarlari);
            if (notlar is null || notlar.Any(GecersizNot) ||
                notlar.Select(not => not.Kimlik).Distinct().Count() != notlar.Count)
            {
                throw new InvalidDataException("Not dosyasında eksik veya geçersiz kayıtlar var.");
            }

            return notlar;
        }
        catch (FileNotFoundException)
        {
            return [];
        }
        catch (DirectoryNotFoundException)
        {
            return [];
        }
    }

    public void Kaydet(List<Not> notlar)
    {
        string klasor = Path.GetDirectoryName(dosyaYolu)!;
        Directory.CreateDirectory(klasor);
        string geciciYol = Path.Combine(klasor, $"{Guid.NewGuid():N}.tmp");

        try
        {
            using (FileStream dosya = new(geciciYol, FileMode.CreateNew, FileAccess.Write))
            {
                JsonSerializer.Serialize(dosya, notlar, JsonAyarlari);
                dosya.Flush(flushToDisk: true);
            }

            File.Move(geciciYol, dosyaYolu, overwrite: true);
        }
        catch
        {
            try
            {
                File.Delete(geciciYol);
            }
            catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
            {
                // Temizlik hatası, kaydetme sırasında oluşan asıl hatayı gizlememeli.
            }

            throw;
        }
    }

    private static bool GecersizNot(Not? not)
    {
        return not is null ||
               not.Kimlik == Guid.Empty ||
               string.IsNullOrWhiteSpace(not.Baslik) ||
               string.IsNullOrWhiteSpace(not.Icerik) ||
               not.OlusturulmaTarihi == default ||
               not.DuzenlenmeTarihi < not.OlusturulmaTarihi;
    }
}
