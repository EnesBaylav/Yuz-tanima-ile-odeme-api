using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IBankRepository : IAsyncRepository<Bank, Guid>, IRepository<Bank, Guid>
{
}