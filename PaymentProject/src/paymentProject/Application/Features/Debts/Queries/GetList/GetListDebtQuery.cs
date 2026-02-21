using Application.Features.Debts.Constants;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using MediatR;
using static Application.Features.Debts.Constants.DebtsOperationClaims;

namespace Application.Features.Debts.Queries.GetList;

public class GetListDebtQuery : IRequest<GetListResponse<GetListDebtListItemDto>>, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListDebts({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetDebts";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListDebtQueryHandler : IRequestHandler<GetListDebtQuery, GetListResponse<GetListDebtListItemDto>>
    {
        private readonly IDebtRepository _debtRepository;
        private readonly IMapper _mapper;

        public GetListDebtQueryHandler(IDebtRepository debtRepository, IMapper mapper)
        {
            _debtRepository = debtRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListDebtListItemDto>> Handle(GetListDebtQuery request, CancellationToken cancellationToken)
        {
            IPaginate<Debt> debts = await _debtRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize, 
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListDebtListItemDto> response = _mapper.Map<GetListResponse<GetListDebtListItemDto>>(debts);
            return response;
        }
    }
}