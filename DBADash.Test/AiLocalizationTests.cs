using DBADashAI.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace DBADash.Test
{
    [TestClass]
    public class AiLocalizationTests
    {
        [TestMethod]
        public void PtBr_LocalizesExampleCategoryAndQuestion()
        {
            var configuration = BuildConfiguration(new Dictionary<string, string?>
            {
                ["AI:ResponseCulture"] = "pt-BR"
            });

            var localizer = new AiExampleLocalizer(configuration, NullLogger<AiExampleLocalizer>.Instance);

            Assert.AreEqual("Backups e Armazenamento", localizer.LocalizeCategory("Backups & Storage"));
            Assert.AreEqual(
                "Existe algum arquivo de banco de dados próximo do tamanho máximo?",
                localizer.LocalizeQuestion("Are any database files close to their max size?"));
            Assert.AreEqual("Untranslated value", localizer.LocalizeQuestion("Untranslated value"));
        }

        [TestMethod]
        public void PtBr_AppendsCultureInstructionsToEmbeddedSystemPrompt()
        {
            var configuration = BuildConfiguration(new Dictionary<string, string?>
            {
                ["AI:ResponseCulture"] = "pt-BR"
            });

            var loader = new SystemPromptLoader(configuration, NullLogger<SystemPromptLoader>.Instance);

            StringAssert.Contains(loader.Source, "embedded resource: DBADashAI.Prompts.system-prompt.txt");
            StringAssert.Contains(loader.Source, "culture prompt: pt-BR");
            StringAssert.Contains(loader.Prompt, "respond in Brazilian Portuguese");
            Assert.IsGreaterThan(27000, loader.Prompt.Length);
        }

        private static IConfiguration BuildConfiguration(Dictionary<string, string?> values) =>
            new ConfigurationBuilder().AddInMemoryCollection(values).Build();
    }
}
