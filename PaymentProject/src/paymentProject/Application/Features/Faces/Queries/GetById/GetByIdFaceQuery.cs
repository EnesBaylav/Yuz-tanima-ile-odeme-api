using Application.Features.Faces.Constants;
using Application.Features.Faces.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.Faces.Constants.FacesOperationClaims;

namespace Application.Features.Faces.Queries.GetById;

public class GetByIdFaceQuery : IRequest<GetByIdFaceResponse>
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdFaceQueryHandler : IRequestHandler<GetByIdFaceQuery, GetByIdFaceResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFaceRepository _faceRepository;
        private readonly FaceBusinessRules _faceBusinessRules;

        public GetByIdFaceQueryHandler(IMapper mapper, IFaceRepository faceRepository, FaceBusinessRules faceBusinessRules)
        {
            _mapper = mapper;
            _faceRepository = faceRepository;
            _faceBusinessRules = faceBusinessRules;
        }

        public async Task<GetByIdFaceResponse> Handle(GetByIdFaceQuery request, CancellationToken cancellationToken)
        {
            Face? face = await _faceRepository.GetAsync(predicate: f => f.Id == request.Id, cancellationToken: cancellationToken);
            await _faceBusinessRules.FaceShouldExistWhenSelected(face);

            GetByIdFaceResponse response = _mapper.Map<GetByIdFaceResponse>(face);
            return response;
        }
    }
}