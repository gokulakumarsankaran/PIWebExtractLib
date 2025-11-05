using Azure;
using Azure.AI.OpenAI;
using PIWebExtractLib.Model;

namespace PIWebExtractLib.Services
{
    public class AzureChatService
    {
        private readonly OpenAIClient _client;
        private readonly string _deployment;

        public AzureChatService(OpenAiConfigs options)
        {
            if (options is null) throw new ArgumentNullException(nameof(options));
            if (string.IsNullOrWhiteSpace(options.Endpoint)) throw new ArgumentException("Endpoint is required", nameof(options));
            if (string.IsNullOrWhiteSpace(options.ApiKey)) throw new ArgumentException("API key is required", nameof(options));
            if (string.IsNullOrWhiteSpace(options.DeploymentName)) throw new ArgumentException("DeploymentName is required", nameof(options));

            _client = new OpenAIClient(new Uri(options.Endpoint), new AzureKeyCredential(options.ApiKey));
            _deployment = options.DeploymentName;
        }

        public async Task<string> GetChatCompletionAsync(string prompt, CancellationToken ct = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(prompt)) throw new ArgumentException("Prompt cannot be empty", nameof(prompt));

                var chatOptions = new ChatCompletionsOptions
                {
                    // Use the Azure-compatible property name expected by the model
                    MaxTokens = 400,
                    Temperature = 0.2f
                };

                chatOptions.Messages.Add(new ChatMessage(ChatRole.System, "You respond with valid JSON only."));
                chatOptions.Messages.Add(new ChatMessage(ChatRole.User, prompt));

                var response = await _client.GetChatCompletionsAsync(_deployment, chatOptions, ct).ConfigureAwait(false);
                var content = response?.Value?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? string.Empty;

                return StripCodeFences(content);
            }
            catch (Exception)
            {

                throw;
            }
        }

        private static string StripCodeFences(string content)
        {
            if (string.IsNullOrWhiteSpace(content)) return string.Empty;

            var lines = content.Split('\n').Select(line => line.Trim()).ToList();

            if (lines.Count > 0 && lines.First().StartsWith("```")) lines.RemoveAt(0);
            if (lines.Count > 0 && lines.Last().StartsWith("```")) lines.RemoveAt(lines.Count - 1);

            return string.Join("\n", lines).Trim();
        }
    }
}
