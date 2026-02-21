using Application.Features.Banks.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Banks.Queries.GetById;

public class GetByIdBankQuery : IRequest<GetByIdBankResponse>
{
    public Guid Id { get; set; }

    public class GetByIdBankQueryHandler : IRequestHandler<GetByIdBankQuery, GetByIdBankResponse>
    {
        private readonly IMapper _mapper;
        private readonly IBankRepository _bankRepository;
        private readonly BankBusinessRules _bankBusinessRules;

        public GetByIdBankQueryHandler(IMapper mapper, IBankRepository bankRepository, BankBusinessRules bankBusinessRules)
        {
            _mapper = mapper;
            _bankRepository = bankRepository;
            _bankBusinessRules = bankBusinessRules;
        }

        public async Task<GetByIdBankResponse> Handle(GetByIdBankQuery request, CancellationToken cancellationToken)
        {
            Bank? bank = await _bankRepository.GetAsync(predicate: b => b.Id == request.Id, cancellationToken: cancellationToken);
            await _bankBusinessRules.BankShouldExistWhenSelected(bank);

            GetByIdBankResponse response = _mapper.Map<GetByIdBankResponse>(bank);
            return response;
        }
    }
}