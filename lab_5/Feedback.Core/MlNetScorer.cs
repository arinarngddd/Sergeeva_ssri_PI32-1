using Microsoft.ML;
using Microsoft.ML.Data;
namespace Feedback.Core;
public class ModelInput
{
    [ColumnName(ModelSchema.InputName), VectorType(ModelSchema.FeatureCount)]
    public float[] Features { get; set; } = new float[ModelSchema.FeatureCount];
}
public class ModelOutput
{
    [ColumnName(ModelSchema.OutputName), VectorType(1)]
    public float[] Probability { get; set; } = [];
}
public sealed class MlNetScorer : IScorer
{
    private readonly PredictionEngine<ModelInput, ModelOutput> predictor;
    public MlNetScorer(string modelPath)
    {
        MLContext context = new MLContext();
        IDataView schema = context.Data.LoadFromEnumerable(new[] { new ModelInput() });
        var pipeline = context.Transforms.ApplyOnnxModel(
            outputColumnName: ModelSchema.OutputName,
            inputColumnName: ModelSchema.InputName, modelFile: modelPath);
        // Fit здесь связывает схему с уже обученной моделью, не обучает веса.
        var transformer = pipeline.Fit(schema);
        try
        {
            predictor = context.Model.CreatePredictionEngine<ModelInput, ModelOutput>(transformer);
        }
        catch { (transformer as IDisposable)?.Dispose(); throw; }
    }
    public float Predict(float[] features)
    {
        if (features is null || features.Length != ModelSchema.FeatureCount)
            throw new ArgumentException("Ожидается вектор из 79 признаков.", nameof(features));

        ModelOutput output = predictor.Predict(new ModelInput { Features = features });
        if (output.Probability is null || output.Probability.Length != 1
            || !float.IsFinite(output.Probability[0]) || output.Probability[0] < 0
            || output.Probability[0] > 1)
            throw new InvalidDataException("Модель вернула неверную вероятность.");
        return output.Probability[0];
    }
    public void Dispose() => predictor.Dispose();
}
