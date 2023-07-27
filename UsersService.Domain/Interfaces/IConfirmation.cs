namespace UsersService.Domain.Interfaces;

public interface IConfirmation
{
    public string Code { get; set; }

    public int CodeSentCount { get; set; }

    public DateTime CodeLastSentAt { get; set; }

    public DateTime CodeGeneratedAt { get; set; }
}