using System.Diagnostics;
namespace Feedback.Core;
public sealed class AnalysisService : IDisposable
{
    private readonly string assets;
    private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
    private TextFeatures? features;
    private IScorer? onnx;
    private IScorer? mlNet;
    private bool disposed;
    public AnalysisService(string assetsFolder) => assets = assetsFolder;
    private IScorer GetScorer(EngineKind kind)
    {
        string path = Path.Combine(assets, "Sentiment.onnx");
        if (kind == EngineKind.OnnxRuntime) return onnx ??= new OnnxScorer(path);
        return mlNet ??= new MlNetScorer(path);
    }
    public async Task<List<PredictionRecord>> AnalyzeAsync(string[] texts, EngineKind kind,
        bool observationMode, IProgress<WorkProgress>? progress, CancellationToken token)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        token.ThrowIfCancellationRequested();
        if (texts is null || texts.Length == 0)
            throw new ArgumentException("Набор отзывов пуст.", nameof(texts));
        if (kind is not (EngineKind.OnnxRuntime or EngineKind.MlNet))
            throw new ArgumentOutOfRangeException(nameof(kind));

        string[] snapshot = texts.ToArray();
        // Один вызов за раз: PredictionEngine не рассчитан на параллельный доступ.
        await gate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            return await Task.Run(async () =>
            {
                token.ThrowIfCancellationRequested();
                features ??= new TextFeatures(Path.Combine(assets, "Vocabulary.json"));
                IScorer scorer = GetScorer(kind);
                var rows = new List<PredictionRecord>(snapshot.Length);
                progress?.Report(new WorkProgress { Done = 0, Total = snapshot.Length });
                foreach (string text in snapshot)
                {
                    token.ThrowIfCancellationRequested();
                    PreparedText prepared = features.Prepare(text);
                    Stopwatch timer = Stopwatch.StartNew();
                    float probability = scorer.Predict(prepared.Features);
                    timer.Stop();
                    token.ThrowIfCancellationRequested();

                    rows.Add(new PredictionRecord
                    {
                        Text = text,
                        Normalized = prepared.Normalized,
                        KnownWords = string.Join(", ", prepared.KnownWords),
                        Engine = kind == EngineKind.OnnxRuntime ? "ONNX Runtime" : "ML.NET",
                        Label = probability >= 0.5f ? "Позитив" : "Негатив",
                        PositiveProbability = probability,
                        InferenceMilliseconds = timer.Elapsed.TotalMilliseconds
                    });
                    progress?.Report(new WorkProgress { Done = rows.Count, Total = snapshot.Length });
                    if (observationMode)
                        await Task.Delay(100, token).ConfigureAwait(false);
                }
                token.ThrowIfCancellationRequested();
                return rows;
            }, token).ConfigureAwait(false);
        }
        finally { gate.Release(); }
    }
    // Вызывать только после завершения ожидаемой операции.
    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        onnx?.Dispose(); mlNet?.Dispose(); gate.Dispose();
    }
}
