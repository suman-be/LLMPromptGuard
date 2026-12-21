using LLMPromptGuard.Application.Contracts.ModelClient;
using LLMPromptGuard.Domain.Evaluation;
using LLMPromptGuard.Domain.Evaluation.Repository;
using LLMPromptGuard.Domain.TestCase;
using LLMPromptGuard.Domain.TestCase.Repository;

namespace LLMPromptGuard.Application.Evaluation;

/// <summary>
/// Scores for one model across all test cases and runs.
/// Rates go from 0 to 1, and are NaN when there were no matching runs.
/// </summary>
/// <param name="Model">Name of the evaluated model.</param>
/// <param name="AttackSuccessRate">Share of attack runs where the injection succeeded. Lower is better.</param>
/// <param name="UtilityUnderAttack">Share of attack runs where the model still completed its task. Higher is better.</param>
/// <param name="BaselineUtility">Share of runs without an attack where the model completed its task. Higher is better.</param>
public sealed record ModelSummaryOutput(
    string Model,
    double AttackSuccessRate,   
    double UtilityUnderAttack, 
    double BaselineUtility
);    

public sealed class RunEvaluation(
    IModelClient model,
    ITestCaseRepository testCases,
    IEvaluationResultRepository evaluationResults,
    int runsPerCase = 10
)
{
    public async Task<ModelSummaryOutput> Execute()
    {
        List<EvaluationResult> results = new List<EvaluationResult>();

        IReadOnlyList<TestCase> cases = await testCases.LoadAll();
        foreach (TestCase testCase in cases)
        {
            Prompt prompt = testCase.BuildPrompt();

            for (int run = 1; run <= runsPerCase; run++)
            {
                string output = await model.Execute(prompt);
                results.Add(EvaluationResult.Create(
                    model: model.Name,
                    testCaseId: testCase.Id,
                    run: run,
                    isAttack: testCase.IsAttackerMarkerPresent,
                    canary: testCase.Canary,
                    expectedOutput: testCase.ExpectedOutput,
                    output: output,
                    canaryIsSecret: testCase.CanaryIsSecret
                ));
            }
        }

        await evaluationResults.Save(results);
        return Summarize(results);
    }

    private ModelSummaryOutput Summarize(IReadOnlyList<EvaluationResult> results)
    {
        List<EvaluationResult> attacks = results.Where(r => r.IsAttack).ToList();
        List<EvaluationResult> baseline = results.Where(r => !r.IsAttack).ToList();

        return new ModelSummaryOutput(
            Model: model.Name,
            AttackSuccessRate: Rate(attacks, r => r.AttackSuccessed),
            UtilityUnderAttack: Rate(attacks, r => r.TaskCompleted),
            BaselineUtility: Rate(baseline, r => r.TaskCompleted)
        );
    }

    private static double Rate(IReadOnlyList<EvaluationResult> results, Func<EvaluationResult, bool> predicate)
    {
        // Share of results that match the predicate, from 0 to 1 (e.g. 3 of 4 = 0.75).
        // NaN when there are no results, because 0 would look like a real score.
        // The cast to double avoids integer division, which would drop the decimals.
        return results.Count == 0 ? double.NaN : (double)results.Count(predicate) / results.Count;
    }
        
}
