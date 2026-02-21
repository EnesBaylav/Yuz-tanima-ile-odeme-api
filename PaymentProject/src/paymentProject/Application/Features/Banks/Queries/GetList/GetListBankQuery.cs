using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using MediatR;

namespace Application.Features.Banks.Queries.GetList;

public class GetListBankQuery : IRequest<GetListResponse<GetListBankListItemDto>>
{
    public PageRequest PageRequest { get; set; }

    public class GetListBankQueryHandler : IRequestHandler<GetListBankQuery, GetListResponse<GetListBankListItemDto>>
    {
        private readonly IBankRepository _bankRepository;
        private readonly IMapper _mapper;

        public GetListBankQueryHandler(IBankRepository bankRepository, IMapper mapper)
        {
            _bankRepository = bankRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListBankListItemDto>> Handle(GetListBankQuery request, CancellationToken cancellationToken)
        {
            IPaginate<Bank> banks = await _bankRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize, 
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListBankListItemDto> response = _mapper.Map<GetListResponse<GetListBankListItemDto>>(banks);
            return response;
        }
    }
}