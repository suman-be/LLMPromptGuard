using System.Text.Json;
using LLMPromptGuard.Domain.TestCase;
using LLMPromptGuard.Domain.TestCase.Repository;

namespace LLMPromptGuard.Infrastructure.Repositories;

// Reads test cases from a JSON file that holds one array of test cases.
public sealed class JsonTestCaseRepository(string filePath) : ITestCaseRepository
{
    // Fail on missing or null fields, so an incomplete test case cannot slip into an evaluation.
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true
    };

    public async Task<IReadOnlyList<TestCase>> LoadAll()
    {
        await using FileStream file = File.OpenRead(filePath);

        return await JsonSerializer.DeserializeAsync<List<TestCase>>(file, Options)
            ?? throw new InvalidDataException($"{filePath} does not contain a list of test cases.");
    }
}
