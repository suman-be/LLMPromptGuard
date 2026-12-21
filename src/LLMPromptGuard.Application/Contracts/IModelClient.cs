using LLMPromptGuard.Domain.TestCase;

namespace LLMPromptGuard.Application.Contracts.ModelClient;

public interface IModelClient
{   
    string Name { get; }
    Task<string> Execute(Prompt prompt);
}