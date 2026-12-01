# YMH219 - Image Classifier (ML.NET ile Görüntü Sınıflandırma)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Etiketli bir görüntü veri setiyle ML.NET kullanarak bir model eğitilecek, ardından Windows Forms uygulamasında seçilen bir görüntünün hangi kategoriye ait olduğu bu modelle tahmin edilecek.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms (`net10.0-windows`)
- ML.NET (NuGet: `Microsoft.ML`)

## Kurulum ve Çalıştırma

1. Depoyu indirin:
   ```
   git clone https://github.com/GurAyDemiroz/YMH219-ImageClassifier.git
   ```
2. `YMH219-ImageClassifier.slnx` dosyasını Visual Studio ile açın (.NET 10 SDK gerekli). NuGet paketleri ilk derlemede otomatik iner.
3. F5 ile çalıştırın. Komut satırından çalıştırmak için `dotnet run --project YMH219-ImageClassifier` yazmanız yeterli.

## Özellikler

Geliştirme devam ediyor. Föydeki asgari gereksinimler:

- [ ] En az iki kategorili etiketli bir veri setiyle model eğitilecek
- [ ] Kullanıcı bir görüntü seçebilecek ve tahmin edilen kategori gösterilecek (görüntü seçme hazır, tahmin yok)
- [x] Seçilen görüntü PictureBox'ta gösterilecek: Görüntü Seç ile jpg, png ve bmp dosyaları açılıyor, resim olmayan bir dosya seçilirse hata mesajı veriliyor
- [ ] Tahmin edilen etiket ve güven skoru (olasılık) gösterilecek
- [ ] Geçersiz/bulunamayan dosya veya model için hata mesajı verilecek

## Öğrenci

- Ad Soyad: Güray Demiröz
- Öğrenci No: 235541101
