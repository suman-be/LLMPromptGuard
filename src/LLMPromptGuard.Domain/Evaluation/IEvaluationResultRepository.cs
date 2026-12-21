namespace LLMPromptGuard.Domain.Evaluation.Repository;

public interface IEvaluationResultRepository
{
    Task Save(IReadOnlyList<EvaluationResult> evaluationResults);
}