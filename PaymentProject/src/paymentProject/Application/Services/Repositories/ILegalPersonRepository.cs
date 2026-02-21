using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface ILegalPersonRepository : IAsyncRepository<LegalPerson, Guid>, IRepository<LegalPerson, Guid>
{
}