#nullable enable
using System;
using System.Collections.Generic;

namespace DBADashGUI.AI
{
    /// <summary>
    /// Localizes non-technical text in the AI Assistant UI. Technical names and
    /// values returned by DBA Dash are intentionally left unchanged.
    /// </summary>
    public sealed class AiUiLocalizer
    {
        private static readonly IReadOnlyDictionary<string, string> PortugueseBrazil =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["Quick Start"] = "Início rápido",
                ["Category"] = "Categoria",
                ["Example Question"] = "Pergunta de exemplo",
                ["Pick a category and a sample question above or enter your own text in the box below."] = "Escolha uma categoria e uma pergunta de exemplo acima ou digite sua pergunta na caixa abaixo.",
                ["Please select an example question"] = "Selecione uma pergunta de exemplo",
                ["Question"] = "Pergunta",
                ["Model"] = "Modelo",
                ["Ask"] = "Perguntar",
                ["Working..."] = "Processando...",
                ["Running AI analysis..."] = "Executando análise de IA...",
                ["AI Summary"] = "Resposta da IA",
                ["Rendered"] = "Visualização",
                ["Raw"] = "Texto original",
                ["Tool Output (JSON)"] = "Saída da ferramenta (JSON)",
                ["All Categories"] = "Todas as categorias",
                ["No examples available"] = "Nenhum exemplo disponível",
                ["Default - configured model"] = "Padrão — modelo configurado",
                ["Enter a question."] = "Digite uma pergunta.",
                ["AI Assistant"] = "Assistente de IA",
                ["Confidence"] = "Confiança",
                ["This response was helpful"] = "Esta resposta foi útil",
                ["This response was not helpful"] = "Esta resposta não foi útil",
                ["AI service not configured - set up a shared service in the repository or configure a local service in Options"] = "Serviço de IA não configurado — configure um serviço compartilhado no repositório ou um serviço local em Opções",
                ["AI service disabled for this repository"] = "Serviço de IA desativado para este repositório",
                ["AI service is starting up..."] = "O serviço de IA está iniciando...",
                ["Waiting for AI service to complete registration. Retrying shortly..."] = "Aguardando o serviço de IA concluir o registro. Uma nova tentativa será feita em breve...",
                ["AI service access restricted"] = "Acesso ao serviço de IA restrito",
                ["You do not have permission to use the AI service. Ask your DBA to grant you the AIUser role in the repository database."] = "Você não tem permissão para usar o serviço de IA. Peça ao DBA para conceder a função AIUser no banco do repositório.",
                ["Could not load examples"] = "Não foi possível carregar os exemplos",
                ["Authentication failed and no API key available for retry."] = "A autenticação falhou e não há chave de API disponível para uma nova tentativa.",
                ["AI request failed"] = "A solicitação à IA falhou",
                ["Please ensure the AI service is running and the API key is configured in the database."] = "Verifique se o serviço de IA está em execução e se a chave de API está configurada no banco de dados.",
                ["The local AI service may be connected to a different repository than the one you are viewing. If AI answers don't match this repository, check the AI service's repository connection."] = "O serviço local de IA pode estar conectado a um repositório diferente do que está sendo exibido. Se as respostas não corresponderem a este repositório, verifique a conexão do serviço de IA.",
                ["Last seen"] = "Visto pela última vez",
                ["Never active"] = "Nunca esteve ativo",
                ["Local"] = "Local",
                ["Shared"] = "Compartilhado",
                ["AI service is not responding"] = "O serviço de IA não está respondendo",
                ["Low"] = "Baixa",
                ["Medium"] = "Média",
                ["High"] = "Alta"
            };

        private readonly bool _usePortuguese;

        public AiUiLocalizer(string? cultureName)
        {
            _usePortuguese = string.Equals(cultureName?.Trim(), "pt-BR", StringComparison.OrdinalIgnoreCase)
                || string.Equals(cultureName?.Trim(), "pt", StringComparison.OrdinalIgnoreCase);
        }

        public string CultureName => _usePortuguese ? "pt-BR" : "en-US";

        public string Get(string englishText) =>
            _usePortuguese && PortugueseBrazil.TryGetValue(englishText, out var translated)
                ? translated
                : englishText;
    }
}
