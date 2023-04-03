namespace UsersService.Domain.Entities;

public class EmailConfirmation
{
    public string Email { get; set; } = string.Empty;

    public bool EmailIsValid { get; set; } = true;

    public string Code { get; set; } = string.Empty;

    public int CodeGenerationsCount { get; set; } = 1;

    public DateTime CodeGeneratedAt { get; set; }

    public DateTime CreatedAt { get; set; }
}