using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class LegalPersonRepository : EfRepositoryBase<LegalPerson, Guid, BaseDbContext>, ILegalPersonRepository
{
    public LegalPersonRepository(BaseDbContext context) : base(context)
    {
    }
}