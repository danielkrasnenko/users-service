namespace UsersService.Domain.Entities;

public class PasswordResetByEmailConfirmation
{
    public long Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;
    
    public int CodeGenerationsCount { get; set; } = 1;

    public DateTime CodeGeneratedAt { get; set; }

    public DateTime CreatedAt { get; set; }
}