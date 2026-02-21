using Application.Features.Accounts.Dtos;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using NArchitecture.Core.Persistence.Repositories;
using System.Linq.Expressions;

namespace Application.Services.Repositories;

public interface IAccountRepository : IAsyncRepository<Account, Guid>, IRepository<Account, Guid>
{
    Task<AccountDto> Get1Async(Expression<Func<AccountDto, bool>> predicate, Func<IQueryable<AccountDto>, IIncludableQueryable<AccountDto, object>>? include = null, bool withDeleted = false, bool enableTracking = true, CancellationToken cancellationToken = default(CancellationToken));
    AccountDto Get1(Expression<Func<AccountDto, bool>> predicate, Func<IQueryable<AccountDto>, IIncludableQueryable<AccountDto, object>>? include = null, bool withDeleted = false, bool enableTracking = true);
}