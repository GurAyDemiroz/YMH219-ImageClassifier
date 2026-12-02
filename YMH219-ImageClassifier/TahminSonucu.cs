using Microsoft.ML.Data;

namespace YMH219_ImageClassifier;

public class TahminSonucu
{
    public string TahminEtiket { get; set; } = "";

    [ColumnName("Score")]
    public float[] Skorlar { get; set; } = new float[0];
}
