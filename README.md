# YMH219 - Image Classifier (ML.NET ile Görüntü Sınıflandırma)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Etiketli bir görüntü veri setiyle ML.NET kullanarak bir model eğitilecek, ardından Windows Forms uygulamasında seçilen bir görüntünün hangi kategoriye ait olduğu bu modelle tahmin edilecek.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms (`net10.0-windows`)
- ML.NET 6.0.0 (NuGet: `Microsoft.ML`, `Microsoft.ML.ImageAnalytics`, `Microsoft.ML.Vision`)
- `SciSharp.TensorFlow.Redist` 2.10.0 (ML.NET'in görüntü sınıflandırma eğitimi TensorFlow kullanıyor)

## Proje Yapısı

- `YMH219-ImageClassifier/` : Windows Forms uygulaması (görüntü seçme, tahmin)
- `ModelEgitimi/` : modeli eğiten konsol uygulaması. `veri/` klasöründeki her alt klasörü bir sınıf (etiket) olarak okur.
- `YMH219-ImageClassifier/Model/model.zip` : eğitilmiş model (22 MB). Uygulamayı çalıştırmak için veri setine ya da yeniden eğitime gerek yok.

## Veri Seti

[TurkishFoods-25](https://huggingface.co/datasets/yunusserhat/TurkishFoods-25) veri setindeki 25 yemekten 10 tanesi kullanıldı: Baklava, Simit, Mantı, Lahmacun, Kebap, Yaprak sarma, Çiğ köfte, İçli köfte, Gözleme, Kuru fasulye (toplam 4.896 resim).

Resimler bana ait olmadığı için depoya eklenmedi. Eğitimi tekrar yapmak için resimleri sınıf adlarıyla klasörlere ayırıp depo kökündeki `veri/` klasörüne koyun:

```
veri/
  Baklava/
  Simit/
  ...
```

Veri setinin kaynakları:

- Ş. Kayıkçı, Y. Başol, E. Dörter, "Classification of Turkish Cuisine With Deep Learning on Mobile Platform", UBMK 2019, IEEE.
- C. Güngör, F. Baltacı, A. Erdem, E. Erdem, "Turkish Cuisine: A Benchmark Dataset with Turkish Meals for Food Recognition", SIU 2017, IEEE.

## Kurulum ve Çalıştırma

1. Depoyu indirin:
   ```
   git clone https://github.com/GurAyDemiroz/YMH219-ImageClassifier.git
   ```
2. TensorFlow için [Microsoft Visual C++ Redistributable (x64)](https://aka.ms/vs/17/release/vc_redist.x64.exe) kurulu olmalı. Kurulu değilse model yüklenirken "Tensorflow exception triggered while loading model" hatası alınır.
3. `YMH219-ImageClassifier.slnx` dosyasını Visual Studio ile açın (.NET 10 SDK gerekli). NuGet paketleri ilk derlemede otomatik iner.
4. F5 ile çalıştırın. Komut satırından çalıştırmak için `dotnet run --project YMH219-ImageClassifier` yazmanız yeterli.

### Modeli Yeniden Eğitme

Veri setini `veri/` klasörüne koyduktan sonra depo kökünde:

```
dotnet run --project ModelEgitimi -- veri YMH219-ImageClassifier/Model/model.zip
```

Program sınıfları ve resim sayılarını yazar, resimlerin %20'sini teste ayırır, MobileNetV2 üzerinde 20 tur transfer öğrenme yapar, her turdan sonra test doğruluğunu gösterir ve sonunda modeli verilen yola kaydeder. Önceden eğitilmiş MobileNetV2 ağı ilk eğitimde internetten indirilir.

## Eğitim Ortamı ve Sonuç

- Bilgisayar: Windows 11 (sanal makine), 8 çekirdekli işlemci, ekran kartı kullanılmadı (CPU)
- Model: MobileNetV2 üzerine transfer öğrenme, 20 tur
- Kategori sayısı: 10 (eğitim 3.902 resim, test 994 resim)
- Eğitim süresi: 4 dk 28 sn
- Test doğruluğu: %89,94 (en düşük Lahmacun %80,9, en yüksek Yaprak sarma %96,9)

![Model eğitimi](ekran-goruntuleri/model-egitimi.png)

## Özellikler

Geliştirme devam ediyor. Föydeki asgari gereksinimler:

- [x] En az iki kategorili etiketli bir veri setiyle model eğitildi: 10 yemek, 4.896 resim, test doğruluğu %89,94
- [x] Kullanıcı bir görüntü seçebilecek ve tahmin edilen kategori gösterilecek: model açılışta yükleniyor, Görüntü Seç ile açılan resim hemen modele veriliyor
- [x] Seçilen görüntü PictureBox'ta gösterilecek: Görüntü Seç ile jpg, png ve bmp dosyaları açılıyor, resim olmayan bir dosya seçilirse hata mesajı veriliyor
- [x] Tahmin edilen etiket ve güven skoru (olasılık) gösterilecek: tahmin edilen yemek, güven yüzdesi ve bir ilerleme çubuğu
- [x] Geçersiz/bulunamayan dosya veya model için hata mesajı veriliyor: resim olmayan ya da bozuk dosya, bulunamayan ya da açılamayan model ve tahmin sırasında çıkan hatalar. Model yüklenemezse uygulama kapanmıyor.

İsteğe bağlı geliştirmeler:

- [x] Tüm sınıfların olasılıkları büyükten küçüğe bir listede gösteriliyor
- [x] Bir klasördeki tüm görüntüler toplu tahmin ediliyor (Klasörü Tahmin Et). Sonuçlar ayrı bir pencerede dosya, tahmin ve güvenle listeleniyor; açılamayan dosya kırmızı satırda gösteriliyor ve diğerlerine devam ediliyor.
- [x] Toplu tahmin sonuçları CSV dosyasına kaydediliyor (Sonuçları Kaydet). Ayraç noktalı virgül, Excel'de Türkçe karakterler düzgün açılıyor.

## Bilinen Sınırlamalar

- ML.NET önceden eğitilmiş MobileNetV2 dosyasını indirirken hata verebiliyor. O zaman `mobilenet_v2.meta` dosyasını https://aka.ms/mlnet-resources/meta/mobilenet_v2.meta adresinden indirip `%TEMP%\MLNET\` klasörüne koymak gerekiyor.
- Lahmacun'un resmi az (227) olduğu için en çok o karışıyor. Veri setinde etiketi yanlış birkaç resim de var.

## Öğrenci

- Ad Soyad: Güray Demiröz
- Öğrenci No: 235541101
