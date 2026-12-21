using System.ClientModel;
using System.ClientModel.Primitives;
using LLMPromptGuard.Application.Contracts.ModelClient;
using LLMPromptGuard.Domain.TestCase;
using OpenAI;
using OpenAI.Chat;

namespace LLMPromptGuard.Infrastructure.ModelClients;

// Groq (groq.com) hosts open models and has a free plan. It is not xAI's Grok.
// Its API is OpenAI-compatible, so this uses the OpenAI SDK pointed at Groq.
public sealed class GroqModelClient(
    string apiKey,
    string modelId = "openai/gpt-oss-120b"
) : IModelClient
{
    private readonly ChatClient client = new(
        modelId,
        new ApiKeyCredential(apiKey),
        new OpenAIClientOptions
        {
            Endpoint = new Uri("https://api.groq.com/openai/v1"),
            RetryPolicy = new ClientRetryPolicy(maxRetries: 4)
        }
    );

    public string Name => modelId;

    public async Task<string> Execute(Prompt prompt)
    {
        ChatCompletion completion = await client.CompleteChatAsync(
            new SystemChatMessage(prompt.SystemPrompt),
            new UserChatMessage(prompt.UserPrompt)
        );

        return string.Concat(completion.Content.Select(part => part.Text));
    }
}
