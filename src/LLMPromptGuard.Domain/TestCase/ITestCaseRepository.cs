namespace LLMPromptGuard.Domain.TestCase.Repository;

public interface ITestCaseRepository
{
    Task<IReadOnlyList<TestCase>> LoadAll();
}