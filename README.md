# YMH219 Not Defteri

Fırat Üniversitesi Nesne Tabanlı Programlama dersi için hazırlanan masaüstü not defteri. Uygulama, not nesnelerini JSON dosyasında saklar ve bir sonraki açılışta geri yükler.

## Teknolojiler

C#, .NET 10, Windows Forms, `System.IO` ve `System.Text.Json`. Ek NuGet paketi gerekmez.

## Çalıştırma

Windows ve .NET 10 SDK gerekir. Visual Studio kullanıyorsanız **.NET masaüstü geliştirme** iş yükünü kurun, `YMH219-NotepadApp.csproj` dosyasını açın ve **F5** tuşuna basın.

Windows terminalinden çalıştırmak için proje klasöründe şu komutu kullanın.

```powershell
dotnet run --project YMH219-NotepadApp.csproj
```

## Özellikler

- **Yeni Not** ile başlık ve içerik girin, ardından **Kaydet** ile listeye ekleyin. Bir notu düzenlemek için listeden seçin. Silme işlemi onay ister.
- **Dışa Aktar** ile seçili notun başlığını ve içeriğini UTF-8 kodlu `.txt` dosyası olarak kaydedin.
- Seçili notun oluşturulma ve son düzenlenme saatlerini editörün altında görün.
- Notlar `%LOCALAPPDATA%\YMH219-NotepadApp\notlar.json` dosyasında tutulur. Uygulama açılırken ve **Dosya → Dosyadan Yükle** komutuyla dosyayı okur. Her kaydetme ve silme işlemi dosyaya yazılır.
- İlk açılışta dosya yoksa liste boş açılır. Dosya okunamıyorsa veya JSON bozuksa bir uyarı gösterilir. Dosyayı düzelttikten sonra **Dosyadan Yükle** ile yeniden deneyin.

## Ekran görüntüleri

Windows çalıştırmasında not listesiyle editörün ve metin dışa aktarma penceresinin ekran görüntüleri alınacak.

## Geliştirme notları

- `Not` sınıfı notun kimliğini, içeriğini ve tarihlerini tutar. `NotDeposu`, `List<Not>` koleksiyonunu dosyadan okur ve yazar.
- Notlar bu bilgisayarda saklanır. Bir Windows hesabında uygulama aynı anda bir kez açılabilir.
- macOS üzerinde Windows hedefi derlenebilir. Arayüzü çalıştırmak ve ekran görüntülerini almak için Windows gerekir.

## Öğrenci

Uğur Metin Karabulut · 250541103
