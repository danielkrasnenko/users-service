namespace UsersService.Core.Services.CodeConfirmationService;

public interface ICodeConfirmationService
{
    public bool TryGenerate(DateTime? lastGeneratedAt, out string code, out DateTime codeGeneratedAt);

    (CodeGenerationResult result, int? timeTillNextGeneration) TryGenerate(DateTime? lastGeneratedAt, int codeGenerationsCount,
        out string code, out DateTime codeGeneratedAt);

    public bool IsExpired(DateTime generatedAt);
}