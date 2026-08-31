using System.Reflection;
using System.Text.Json;

namespace DBADashAI.Services
{
    /// <summary>
    /// Localizes AI example categories and questions without changing repository seed data.
    /// An optional JSON file can override the embedded culture resource.
    /// </summary>
    public sealed class AiExampleLocalizer
    {
        private const string ResourcePrefix = "DBADashAI.Localization.ai-examples.";
        private readonly Dictionary<string, string> _categories;
        private readonly Dictionary<string, string> _questions;

        public AiExampleLocalizer(IConfiguration configuration, ILogger<AiExampleLocalizer> logger)
        {
            Culture = configuration["AI:ResponseCulture"]?.Trim() ?? string.Empty;
            var configuredPath = configuration["AI:ExampleTranslationsPath"]?.Trim();
            var translations = Load(Culture, configuredPath, logger);
            _categories = translations?.Categories ?? new(StringComparer.Ordinal);
            _questions = translations?.Questions ?? new(StringComparer.Ordinal);
        }

        public string Culture { get; }

        public string LocalizeCategory(string value) =>
            _categories.TryGetValue(value, out var localized) ? localized : value;

        public string LocalizeQuestion(string value) =>
            _questions.TryGetValue(value, out var localized) ? localized : value;

        private static TranslationSet? Load(string culture, string? configuredPath, ILogger logger)
        {
            if (!string.IsNullOrWhiteSpace(configuredPath))
            {
                var fullPath = Path.IsPathRooted(configuredPath)
                    ? configuredPath
                    : Path.Combine(AppContext.BaseDirectory, configuredPath);
                if (File.Exists(fullPath))
                {
                    logger.LogInformation("AI example translations loaded from {Path}", fullPath);
                    return Deserialize(File.ReadAllText(fullPath));
                }

                logger.LogWarning("AI:ExampleTranslationsPath '{Path}' was not found", fullPath);
            }

            if (string.IsNullOrWhiteSpace(culture) || culture.StartsWith("en", StringComparison.OrdinalIgnoreCase))
                return null;

            var resourceName = ResourcePrefix + culture + ".json";
            var assembly = Assembly.GetExecutingAssembly();
            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream is null)
            {
                logger.LogWarning("No embedded AI example translations found for culture {Culture}", culture);
                return null;
            }

            using var reader = new StreamReader(stream);
            logger.LogInformation("AI example translations loaded for culture {Culture}", culture);
            return Deserialize(reader.ReadToEnd());
        }

        private static TranslationSet Deserialize(string json) =>
            JsonSerializer.Deserialize<TranslationSet>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new TranslationSet();

        private sealed class TranslationSet
        {
            public Dictionary<string, string> Categories { get; set; } = new(StringComparer.Ordinal);
            public Dictionary<string, string> Questions { get; set; } = new(StringComparer.Ordinal);
        }
    }
}
