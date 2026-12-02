using Microsoft.ML;
using Microsoft.ML.Data;

namespace YMH219_ImageClassifier;

public class Siniflandirici
{
    MLContext ml = new MLContext();
    PredictionEngine<GoruntuGirdisi, TahminSonucu> motor;

    public string[] Siniflar { get; private set; }

    public Siniflandirici(string modelYolu)
    {
        if (!File.Exists(modelYolu))
        {
            throw new FileNotFoundException("Model dosyası bulunamadı: " + modelYolu);
        }

        ITransformer model = ml.Model.Load(modelYolu, out DataViewSchema sema);
        motor = ml.Model.CreatePredictionEngine<GoruntuGirdisi, TahminSonucu>(model);

        VBuffer<ReadOnlyMemory<char>> adlar = default;
        motor.OutputSchema["Score"].GetSlotNames(ref adlar);
        Siniflar = new string[adlar.Length];
        int i = 0;
        foreach (ReadOnlyMemory<char> ad in adlar.DenseValues())
        {
            Siniflar[i] = ad.ToString();
            i++;
        }
    }
}
