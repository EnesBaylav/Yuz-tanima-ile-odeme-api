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

namespace Application.Features.Faces.Commands.Create;

public class CreateFaceCommand : IRequest<CreatedFaceResponse>, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid RealPersonId { get; set; }
    public required Guid CardId { get; set; }
    public required byte[]? FaceEncoding { get; set; }
    public required byte[]? FaceImage { get; set; }
    //public required string FilePath { get; set; }

    public string[] Roles => [Admin, Write, FacesOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetFaces"];

    public class CreateFaceCommandHandler : IRequestHandler<CreateFaceCommand, CreatedFaceResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFaceRepository _faceRepository;
        private readonly FaceBusinessRules _faceBusinessRules;

        public CreateFaceCommandHandler(IMapper mapper, IFaceRepository faceRepository,
                                         FaceBusinessRules faceBusinessRules)
        {
            _mapper = mapper;
            _faceRepository = faceRepository;
            _faceBusinessRules = faceBusinessRules;
        }

        public async Task<CreatedFaceResponse> Handle(CreateFaceCommand request, CancellationToken cancellationToken)
        {
            Face face = _mapper.Map<Face>(request);

            await _faceRepository.AddAsync(face);

            CreatedFaceResponse response = _mapper.Map<CreatedFaceResponse>(face);
            return response;
        }
    }
}