namespace UsersService.Domain.Entities;

public class EmailConfirmation
{
    public string Email { get; set; } = null!;

    public bool EmailValid { get; set; } = true;

    public string Code { get; set; } = null!;

    public int CodeSentCount { get; set; } = 1;

    public DateTime CodeGeneratedAt { get; set; }

    public DateTime CodeLastSentAt { get; set; }

    public DateTime CreatedAt { get; set; }
}