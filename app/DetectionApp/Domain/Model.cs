using Microsoft.ML;
using Microsoft.ML.Data;
using BERTTokenizers;

namespace DetectionApp.Domain
{
    public class BertInput
    {
        [VectorType(1, 512)]
        [ColumnName("input_ids")]
        public long[]? InputIds { get; set; }

        [VectorType(1, 512)]
        [ColumnName("attention_mask")]
        public long[]? AttentionMask { get; set; }

        [VectorType(1, 512)]
        [ColumnName("token_type_ids")]
        public long[]? TypeIds { get; set; }
    }

    public class BertOutput
    {
        [ColumnName("output")]
        public float[]? PredictedLabel { get; set; }
    }

    class Model
    {
        private static float[] Softmax(float[] logits)
        {
            float max = logits.Max();
            float scale = 0.0f;
            for (int i = 0; i < logits.Length; i++)
            {
                scale += (float)Math.Exp(logits[i] - max);
            }
            float[] result = new float[logits.Length];
            for (int i = 0; i < logits.Length; i++)
            {
                result[i] = (float)Math.Exp(logits[i] - max) / scale;
            }
            return result;
        }

        public static string SanitizeText(string text)
        {
            text = System.Text.RegularExpressions.Regex.Replace(text, @"[^\u0020-\u007E]", string.Empty);
            return text;
        }

        public static float EvaluateText(string text)
        {
            text = SanitizeText(text);

            MLContext mlContext = new MLContext();

            string modelPath = "E:\\Licenta\\results\\bert\\model_detector.onnx";
            var pipeline = mlContext.Transforms.ApplyOnnxModel(modelPath);

            IDataView emptyDataView = mlContext.Data.LoadFromEnumerable(new List<BertInput>());
            ITransformer model = pipeline.Fit(emptyDataView);

            var predictionEngine = mlContext.Model.CreatePredictionEngine<BertInput, BertOutput>(model);

            var tokenizer = new BertUncasedBaseTokenizer();

            var encoded = tokenizer.Encode(512, text);

            var bertInput = new BertInput()
            {
                InputIds = encoded.Select(t => t.InputIds).ToArray(),
                AttentionMask = encoded.Select(t => t.AttentionMask).ToArray(),
                TypeIds = encoded.Select(t => t.TokenTypeIds).ToArray()
            };

            var result = predictionEngine.Predict(bertInput);

            if (result.PredictedLabel == null)
            {
                return -1;
            }

            return Softmax(result.PredictedLabel)[1];
        }
    }
}
