using Application.Features.Faces.Constants;
using Application.Features.Faces.Constants;
using Application.Features.Faces.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.Faces.Constants.FacesOperationClaims;

namespace Application.Features.Faces.Commands.Delete;

public class DeleteFaceCommand : IRequest<DeletedFaceResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, FacesOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetFaces"];

    public class DeleteFaceCommandHandler : IRequestHandler<DeleteFaceCommand, DeletedFaceResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFaceRepository _faceRepository;
        private readonly FaceBusinessRules _faceBusinessRules;

        public DeleteFaceCommandHandler(IMapper mapper, IFaceRepository faceRepository,
                                         FaceBusinessRules faceBusinessRules)
        {
            _mapper = mapper;
            _faceRepository = faceRepository;
            _faceBusinessRules = faceBusinessRules;
        }

        public async Task<DeletedFaceResponse> Handle(DeleteFaceCommand request, CancellationToken cancellationToken)
        {
            Face? face = await _faceRepository.GetAsync(predicate: f => f.Id == request.Id, cancellationToken: cancellationToken);
            await _faceBusinessRules.FaceShouldExistWhenSelected(face);

            await _faceRepository.DeleteAsync(face!);

            DeletedFaceResponse response = _mapper.Map<DeletedFaceResponse>(face);
            return response;
        }
    }
}