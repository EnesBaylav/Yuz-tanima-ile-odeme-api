using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.Faces;

public interface IFaceService
{
    Task<Face?> GetAsync(
        Expression<Func<Face, bool>> predicate,
        Func<IQueryable<Face>, IIncludableQueryable<Face, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<Face>?> GetListAsync(
        Expression<Func<Face, bool>>? predicate = null,
        Func<IQueryable<Face>, IOrderedQueryable<Face>>? orderBy = null,
        Func<IQueryable<Face>, IIncludableQueryable<Face, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<Face> AddAsync(Face face);
    Task<Face> UpdateAsync(Face face);
    Task<Face> DeleteAsync(Face face, bool permanent = false);
    Task<Card> StartFaceRecognitionAsync(int durationSeconds);

    Task<byte[]> GenerateFaceEncoding(byte[] imageData);
    Task<Card> StartFaceRecognitionAsync1(int durationSeconds);
}
