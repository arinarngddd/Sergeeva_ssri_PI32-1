using System.Text.Json;
using System.Text.RegularExpressions;
namespace Feedback.Core;
public sealed class TextFeatures
{
    private readonly string[] vocabulary;
    public TextFeatures(string vocabularyPath)
    {
        vocabulary = JsonSerializer.Deserialize<string[]>(File.ReadAllText(vocabularyPath))
            ?? throw new InvalidDataException("Словарь отсутствует.");
        if (vocabulary.Length != ModelSchema.FeatureCount || vocabulary.Any(string.IsNullOrWhiteSpace)
            || vocabulary.Distinct(StringComparer.Ordinal).Count() != vocabulary.Length)
            throw new InvalidDataException("Словарь не соответствует подготовленной модели.");
    }
    public PreparedText Prepare(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Введите отзыв.", nameof(text));

        // Словарь и модель используют нижний регистр, е вместо ё и бинарные признаки.
        string normalized = text.ToLowerInvariant().Replace('ё', 'е');
        string[] words = Regex.Matches(normalized, "[a-zа-я]+")
            .Select(match => match.Value).ToArray();
        var wordSet = words.ToHashSet(StringComparer.Ordinal);
        float[] vector = vocabulary.Select(word => wordSet.Contains(word) ? 1f : 0f).ToArray();
        string[] known = vocabulary.Where(wordSet.Contains).ToArray();
        if (known.Length == 0)
            throw new ArgumentException("В отзыве нет слов из словаря модели.", nameof(text));

        return new PreparedText
        {
            Normalized = string.Join(" ", words),
            Words = words,
            KnownWords = known,
            Features = vector
        };
    }
}
