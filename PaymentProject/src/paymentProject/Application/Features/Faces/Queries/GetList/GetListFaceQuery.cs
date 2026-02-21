using Application.Features.Faces.Constants;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using MediatR;
using static Application.Features.Faces.Constants.FacesOperationClaims;

namespace Application.Features.Faces.Queries.GetList;

public class GetListFaceQuery : IRequest<GetListResponse<GetListFaceListItemDto>>, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListFaces({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetFaces";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListFaceQueryHandler : IRequestHandler<GetListFaceQuery, GetListResponse<GetListFaceListItemDto>>
    {
        private readonly IFaceRepository _faceRepository;
        private readonly IMapper _mapper;

        public GetListFaceQueryHandler(IFaceRepository faceRepository, IMapper mapper)
        {
            _faceRepository = faceRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListFaceListItemDto>> Handle(GetListFaceQuery request, CancellationToken cancellationToken)
        {
            IPaginate<Face> faces = await _faceRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize, 
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListFaceListItemDto> response = _mapper.Map<GetListResponse<GetListFaceListItemDto>>(faces);
            return response;
        }
    }
}