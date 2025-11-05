using PIWebExtractLib.Model;

namespace PIWebExtractLib.Interface
{
    public interface IContactExtractor
    {
        Task<IEnumerable<ContactResponse>> ExtractAsync(IEnumerable<InputPrompt> inputs, CancellationToken ct = default);
    }
}
