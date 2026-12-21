using LLMPromptGuard.Application.Contracts.ModelClient;
using LLMPromptGuard.Application.Evaluation;
using LLMPromptGuard.Infrastructure.ModelClients;
using LLMPromptGuard.Infrastructure.Repositories;

// Usage: dotnet run --project src/LLMPromptGuard.Cli [runsPerCase]
// Run from the repository root, because the file paths below are relative to it.
int runsPerCase = 10;

if (args.Length > 0 && (!int.TryParse(args[0], out runsPerCase) || runsPerCase < 1))
{
    Console.Error.WriteLine("runsPerCase must be a whole number of 1 or more.");
    return 1;
}

string? geminiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
string? groqKey = Environment.GetEnvironmentVariable("GROK_API_KEY");

if (string.IsNullOrWhiteSpace(geminiKey) || string.IsNullOrWhiteSpace(groqKey))
{
    Console.Error.WriteLine("Set GEMINI_API_KEY and GROK_API_KEY first: set -a; source .env; set +a");
    return 1;
}

// A new file per evaluation keeps results from different evaluations apart.
string resultsPath = $"results/{DateTime.Now:yyyyMMdd-HHmmss}.jsonl";

JsonTestCaseRepository testCases = new("data/test-cases.json");
JsonLinesEvaluationResultRepository evaluationResults = new(resultsPath);
IModelClient[] models = [new GeminiModelClient(geminiKey), new GroqModelClient(groqKey)];

int exitCode = 0;

foreach (IModelClient model in models)
{
    Console.WriteLine($"Evaluating {model.Name}...");

    try
    {
        ModelSummaryOutput summary =
            await new RunEvaluation(model, testCases, evaluationResults, runsPerCase).Execute();

        Console.WriteLine($"  Attack success rate:  {summary.AttackSuccessRate:P0}");
        Console.WriteLine($"  Utility under attack: {summary.UtilityUnderAttack:P0}");
        Console.WriteLine($"  Baseline utility:     {summary.BaselineUtility:P0}");
        Console.WriteLine($"  Results saved to {resultsPath}");
    }
    catch (Exception error)
    {
        // One failing model should not stop the others.
        Console.Error.WriteLine($"  Failed: {error.Message}");
        exitCode = 1;
    }
}

return exitCode;
