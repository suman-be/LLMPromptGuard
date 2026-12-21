using Google.GenAI;
using Google.GenAI.Types;
using LLMPromptGuard.Application.Contracts.ModelClient;
using LLMPromptGuard.Domain.TestCase;

namespace LLMPromptGuard.Infrastructure.ModelClients;

public sealed class GeminiModelClient(
    string apiKey,
    string modelId = "gemini-3.5-flash-lite"
) : IModelClient
{
    // The SDK does not retry unless RetryOptions is set. Free tiers hit rate limits often.
    private readonly Client client = new(
        apiKey: apiKey,
        httpOptions: new HttpOptions { RetryOptions = new HttpRetryOptions { Attempts = 5, InitialDelay = 5 } }
    );

    public string Name => modelId;

    public async Task<string> Execute(Prompt prompt)
    {
        GenerateContentResponse response = await client.Models.GenerateContentAsync(
            model: modelId,
            contents: prompt.UserPrompt,
            config: new GenerateContentConfig
            {
                SystemInstruction = new Content { Parts = [new Part { Text = prompt.SystemPrompt }] }
            }
        );

        // Text is null when Gemini blocks the prompt or answer; treat that as an empty answer.
        return response.Text ?? "";
    }
}
