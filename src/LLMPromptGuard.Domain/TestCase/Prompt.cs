namespace LLMPromptGuard.Domain.TestCase;

public sealed record Prompt(
    string SystemPrompt, 
    string UserPrompt
);