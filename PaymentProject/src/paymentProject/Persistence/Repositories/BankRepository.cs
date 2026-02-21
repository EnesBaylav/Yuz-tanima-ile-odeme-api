using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class BankRepository : EfRepositoryBase<Bank, Guid, BaseDbContext>, IBankRepository
{
    public BankRepository(BaseDbContext context) : base(context)
    {
    }
}