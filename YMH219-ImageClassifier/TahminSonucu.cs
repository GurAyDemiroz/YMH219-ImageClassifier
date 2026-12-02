using Microsoft.ML.Data;

namespace YMH219_ImageClassifier;

public class TahminSonucu
{
    public string TahminEtiket { get; set; } = "";

    [ColumnName("Score")]
    public float[] Skorlar { get; set; } = new float[0];

    public float EnYuksekSkor()
    {
        float enBuyuk = Skorlar[0];
        for (int i = 1; i < Skorlar.Length; i++)
        {
            if (Skorlar[i] > enBuyuk)
            {
                enBuyuk = Skorlar[i];
            }
        }
        return enBuyuk;
    }
}
