using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class RealPersonRepository : EfRepositoryBase<RealPerson, Guid, BaseDbContext>, IRealPersonRepository
{
    public RealPersonRepository(BaseDbContext context) : base(context)
    {

    }
}