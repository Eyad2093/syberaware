using IBT.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IBT.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
