namespace UsersService.Domain.Interfaces;

public interface IConfirmation
{
    public string Code { get; set; }

    public int CodeGenerationsCount { get; set; }

    public DateTime CodeGeneratedAt { get; set; }
}