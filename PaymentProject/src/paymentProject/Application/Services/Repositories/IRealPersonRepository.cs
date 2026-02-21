using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IRealPersonRepository : IAsyncRepository<RealPerson, Guid>, IRepository<RealPerson, Guid>
{
}