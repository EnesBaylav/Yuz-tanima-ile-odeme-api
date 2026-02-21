using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class FaceRepository : EfRepositoryBase<Face, Guid, BaseDbContext>, IFaceRepository
{
    public FaceRepository(BaseDbContext context) : base(context)
    {
    }
}