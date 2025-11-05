using System.Text;
using System.Text.Json;
using PIWebExtractLib.Interface;
using PIWebExtractLib.Model;
using PIWebExtractLib.Services;

namespace PIWebExtractLib
{
    public class ContactExtractor : IContactExtractor, IDisposable
    {
        private readonly AzureChatService _chatService;
        private bool _disposed;

        public ContactExtractor(OpenAiConfigs options)
        {
            if (options is null) throw new ArgumentNullException(nameof(options));
            _chatService = new AzureChatService(options);
        }

        public async Task<IEnumerable<ContactResponse>> ExtractAsync(IEnumerable<InputPrompt> inputs, CancellationToken ct = default)
        {
            var results = new List<ContactResponse>();
            foreach (var input in inputs)
            {
                var prompt = BuildPrompt(input);
                var content = await _chatService.GetChatCompletionAsync(prompt, ct).ConfigureAwait(false);

                var result = new ContactResponse { RawJson = content };
                try
                {
                    using var doc = JsonDocument.Parse(content);
                    var root = doc.RootElement;
                    result.FullName = root.TryGetProperty("fullName", out var p) && p.ValueKind != JsonValueKind.Null ? p.GetString() : null;
                    result.Email = root.TryGetProperty("email", out p) && p.ValueKind != JsonValueKind.Null ? p.GetString() : null;
                    result.Phone = root.TryGetProperty("phone", out p) && p.ValueKind != JsonValueKind.Null ? p.GetString() : null;
                    result.Address = root.TryGetProperty("address", out p) && p.ValueKind != JsonValueKind.Null ? p.GetString() : null;
                    result.Company = root.TryGetProperty("company", out p) && p.ValueKind != JsonValueKind.Null ? p.GetString() : null;
                }
                catch
                {
                    // leave RawJson for inspection when parsing fails
                }

                results.Add(result);
            }

            return results;
        }

        private static string BuildPrompt(InputPrompt t)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Extract a contact JSON object from the following fields.");
            sb.AppendLine($"FieldA: {t.AuthorName}");
            sb.AppendLine($"FieldB: {t.Affiliation}");
            sb.AppendLine($"FieldC: {t.University}");
            sb.AppendLine();
            sb.AppendLine("Return JSON only with the keys: fullName, email, phone, address, company. Use null when unknown.");
            return sb.ToString();
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
        }
    }
}