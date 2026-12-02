using System.Diagnostics;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Vision;

namespace ModelEgitimi;

public class ModelEgitici
{
    MLContext ml = new MLContext(1);
    ITransformer? model;
    DataViewSchema? sema;
    IDataView? egitimVerisi;
    IDataView? testVerisi;

    public int TurSayisi { get; set; }
    public double TestOrani { get; set; }
    public int EgitimResimSayisi { get; private set; }
    public int TestResimSayisi { get; private set; }
    public TimeSpan EgitimSuresi { get; private set; }

    public ModelEgitici(int turSayisi, double testOrani)
    {
        this.TurSayisi = turSayisi;
        this.TestOrani = testOrani;
    }

    public void VeriyiHazirla(VeriSeti veriSeti)
    {
        IDataView veri = ml.Data.LoadFromEnumerable(veriSeti.Goruntuler);
        veri = ml.Data.ShuffleRows(veri, 1);

        IEstimator<ITransformer> onIsleme = ml.Transforms.Conversion.MapValueToKey("EtiketNo", "Etiket")
            .Append(ml.Transforms.LoadRawImageBytes("Resim", null, "Yol"));
        IDataView hazirVeri = onIsleme.Fit(veri).Transform(veri);
        sema = hazirVeri.Schema;

        DataOperationsCatalog.TrainTestData bolunmus = ml.Data.TrainTestSplit(hazirVeri, TestOrani, null, 1);
        egitimVerisi = bolunmus.TrainSet;
        testVerisi = bolunmus.TestSet;
        EgitimResimSayisi = SatirSay(egitimVerisi);
        TestResimSayisi = SatirSay(testVerisi);
    }

    public void Egit()
    {
        if (egitimVerisi == null || testVerisi == null)
        {
            throw new InvalidOperationException("Önce veri hazırlanmalı.");
        }

        ImageClassificationTrainer.Options secenekler = new ImageClassificationTrainer.Options();
        secenekler.FeatureColumnName = "Resim";
        secenekler.LabelColumnName = "EtiketNo";
        secenekler.Arch = ImageClassificationTrainer.Architecture.MobilenetV2;
        secenekler.Epoch = TurSayisi;
        secenekler.BatchSize = 10;
        secenekler.LearningRate = 0.01f;
        secenekler.ValidationSet = testVerisi;
        secenekler.WorkspacePath = Path.Combine(Path.GetTempPath(), "YMH219-ImageClassifier");
        secenekler.MetricsCallback = TurBitti;

        IEstimator<ITransformer> egitim = ml.MulticlassClassification.Trainers.ImageClassification(secenekler)
            .Append(ml.Transforms.Conversion.MapKeyToValue("TahminEtiket", "PredictedLabel"));

        Stopwatch kronometre = Stopwatch.StartNew();
        model = egitim.Fit(egitimVerisi);
        kronometre.Stop();
        EgitimSuresi = kronometre.Elapsed;
    }

    public MulticlassClassificationMetrics Degerlendir()
    {
        if (model == null || testVerisi == null)
        {
            throw new InvalidOperationException("Model henüz eğitilmedi.");
        }

        IDataView tahminler = model.Transform(testVerisi);
        return ml.MulticlassClassification.Evaluate(tahminler, "EtiketNo");
    }

    public void Kaydet(string yol)
    {
        if (model == null || sema == null)
        {
            throw new InvalidOperationException("Model henüz eğitilmedi.");
        }

        string? klasor = Path.GetDirectoryName(Path.GetFullPath(yol));
        if (klasor != null)
        {
            Directory.CreateDirectory(klasor);
        }
        ml.Model.Save(model, sema, yol);
    }

    void TurBitti(ImageClassificationTrainer.ImageClassificationMetrics olcum)
    {
        if (olcum.Train != null && olcum.Train.DatasetUsed == ImageClassificationTrainer.ImageClassificationMetrics.Dataset.Validation)
        {
            Console.WriteLine("Tur " + (olcum.Train.Epoch + 1) + "/" + TurSayisi + "  test doğruluğu: " + olcum.Train.Accuracy.ToString("P1"));
        }
    }

    static int SatirSay(IDataView veri)
    {
        int sayac = 0;
        foreach (string etiket in veri.GetColumn<string>("Etiket"))
        {
            sayac++;
        }
        return sayac;
    }
}
