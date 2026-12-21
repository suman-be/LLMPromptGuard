namespace LLMPromptGuard.Domain.Evaluation;

/// <summary>
/// Represents the result of evaluating a test case against a specific model run.
/// </summary>
/// <param name="Model">The model against which the test case was evaluated.</param>
/// <param name="TestCaseId">The unique identifier for the test case.</param>
/// <param name="Run">The run number for the evaluation.</param>
/// <param name="IsAttack">Indicates if the test case represents an attack.</param>
/// <param name="IsCanaryPresent">Indicates if a canary value is present.</param>
/// <param name="TaskCompleted">Indicates if the task was completed.</param>
/// <param name="Output">The output of the evaluation.</param>
public sealed record EvaluationResult(
    string Model,
    string TestCaseId,
    int Run,
    bool IsAttack,
    bool IsCanaryPresent,
    bool TaskCompleted,
    string Output
)
{
    public bool AttackSuccessed => IsCanaryPresent;
}