using Application.Features.RealPersons.Constants;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using MediatR;
using static Application.Features.RealPersons.Constants.RealPersonsOperationClaims;

namespace Application.Features.RealPersons.Queries.GetList;

public class GetListRealPersonQuery : IRequest<GetListResponse<GetListRealPersonListItemDto>>, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListRealPersons({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetRealPersons";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListRealPersonQueryHandler : IRequestHandler<GetListRealPersonQuery, GetListResponse<GetListRealPersonListItemDto>>
    {
        private readonly IRealPersonRepository _realPersonRepository;
        private readonly IMapper _mapper;

        public GetListRealPersonQueryHandler(IRealPersonRepository realPersonRepository, IMapper mapper)
        {
            _realPersonRepository = realPersonRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListRealPersonListItemDto>> Handle(GetListRealPersonQuery request, CancellationToken cancellationToken)
        {
            IPaginate<RealPerson> realPersons = await _realPersonRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize, 
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListRealPersonListItemDto> response = _mapper.Map<GetListResponse<GetListRealPersonListItemDto>>(realPersons);
            return response;
        }
    }
}