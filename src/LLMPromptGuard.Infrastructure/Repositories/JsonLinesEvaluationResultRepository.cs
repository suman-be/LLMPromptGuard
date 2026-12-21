using System.Text.Json;
using LLMPromptGuard.Domain.Evaluation;
using LLMPromptGuard.Domain.Evaluation.Repository;

namespace LLMPromptGuard.Infrastructure.Repositories;

// Appends one JSON object per line, so saving a second model keeps the results of the first.
public sealed class JsonLinesEvaluationResultRepository(string filePath) : IEvaluationResultRepository
{
    public async Task Save(IReadOnlyList<EvaluationResult> evaluationResults)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(filePath))!);

        await File.AppendAllLinesAsync(
            filePath,
            evaluationResults.Select(result => JsonSerializer.Serialize(result, JsonSerializerOptions.Web))
        );
    }
}
