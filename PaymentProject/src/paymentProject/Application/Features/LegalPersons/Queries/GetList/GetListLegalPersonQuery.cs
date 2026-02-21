using Application.Features.LegalPersons.Constants;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using MediatR;
using static Application.Features.LegalPersons.Constants.LegalPersonsOperationClaims;

namespace Application.Features.LegalPersons.Queries.GetList;

public class GetListLegalPersonQuery : IRequest<GetListResponse<GetListLegalPersonListItemDto>>, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListLegalPersons({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetLegalPersons";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListLegalPersonQueryHandler : IRequestHandler<GetListLegalPersonQuery, GetListResponse<GetListLegalPersonListItemDto>>
    {
        private readonly ILegalPersonRepository _legalPersonRepository;
        private readonly IMapper _mapper;

        public GetListLegalPersonQueryHandler(ILegalPersonRepository legalPersonRepository, IMapper mapper)
        {
            _legalPersonRepository = legalPersonRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListLegalPersonListItemDto>> Handle(GetListLegalPersonQuery request, CancellationToken cancellationToken)
        {
            IPaginate<LegalPerson> legalPersons = await _legalPersonRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize, 
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListLegalPersonListItemDto> response = _mapper.Map<GetListResponse<GetListLegalPersonListItemDto>>(legalPersons);
            return response;
        }
    }
}