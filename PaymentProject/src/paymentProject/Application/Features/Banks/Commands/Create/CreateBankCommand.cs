using Application.Features.Banks.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;

namespace Application.Features.Banks.Commands.Create;

public class CreateBankCommand : IRequest<CreatedBankResponse>, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required string BankName { get; set; }
    public required string BankAdress { get; set; }
    public required string BankNumber { get; set; }

    public bool BypassCache { get; }

    public string? CacheKey { get; }

    public string[]? CacheGroupKey => ["GetBanks"];

    public class CreateBankCommandHandler : IRequestHandler<CreateBankCommand, CreatedBankResponse>
    {
        private readonly IMapper _mapper;
        private readonly IBankRepository _bankRepository;
        private readonly BankBusinessRules _bankBusinessRules;

        public CreateBankCommandHandler(IMapper mapper, IBankRepository bankRepository,
                                         BankBusinessRules bankBusinessRules)
        {
            _mapper = mapper;
            _bankRepository = bankRepository;
            _bankBusinessRules = bankBusinessRules;
        }

        public async Task<CreatedBankResponse> Handle(CreateBankCommand request, CancellationToken cancellationToken)
        {
            Bank bank = _mapper.Map<Bank>(request);

            await _bankRepository.AddAsync(bank);

            CreatedBankResponse response = _mapper.Map<CreatedBankResponse>(bank);
            return response;
        }
    }
}