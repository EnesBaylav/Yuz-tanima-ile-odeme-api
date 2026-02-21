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

namespace Application.Features.Faces.Commands.Update;

public class UpdateFaceCommand : IRequest<UpdatedFaceResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid RealPersonId { get; set; }
    public required Guid CardId { get; set; }

    public string[] Roles => [Admin, Write, FacesOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetFaces"];

    public class UpdateFaceCommandHandler : IRequestHandler<UpdateFaceCommand, UpdatedFaceResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFaceRepository _faceRepository;
        private readonly FaceBusinessRules _faceBusinessRules;

        public UpdateFaceCommandHandler(IMapper mapper, IFaceRepository faceRepository,
                                         FaceBusinessRules faceBusinessRules)
        {
            _mapper = mapper;
            _faceRepository = faceRepository;
            _faceBusinessRules = faceBusinessRules;
        }

        public async Task<UpdatedFaceResponse> Handle(UpdateFaceCommand request, CancellationToken cancellationToken)
        {
            Face? face = await _faceRepository.GetAsync(predicate: f => f.Id == request.Id, cancellationToken: cancellationToken);
            await _faceBusinessRules.FaceShouldExistWhenSelected(face);
            face = _mapper.Map(request, face);

            await _faceRepository.UpdateAsync(face!);

            UpdatedFaceResponse response = _mapper.Map<UpdatedFaceResponse>(face);
            return response;
        }
    }
}