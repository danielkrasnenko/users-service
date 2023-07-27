using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.ValueGeneration;

namespace UsersService.Infrastructure.Utils.Database;

public class SequentialGuidGenerator : ValueGenerator<Guid>
{
    public override Guid Next(EntityEntry entry) => UUIDNext.Uuid.NewSequential();

    public override bool GeneratesTemporaryValues => false;
}