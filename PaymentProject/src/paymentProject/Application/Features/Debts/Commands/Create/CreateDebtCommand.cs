using Application.Features.Debts.Constants;
using Application.Features.Debts.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.Debts.Constants.DebtsOperationClaims;

namespace Application.Features.Debts.Commands.Create;

public class CreateDebtCommand : IRequest<CreatedDebtResponse>, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid CardId { get; set; }
    public required decimal CreditDebt { get; set; }
    public required decimal InterestRate { get; set; }
    public required DateTime StatementDate { get; set; }
    public required DateTime LastPaymentTime { get; set; }
    public required decimal DelayInterest { get; set; }
    public required decimal MinimumAmount { get; set; }
    public required Boolean IsLastPayment { get; set; }

    public string[] Roles => [Admin, Write, DebtsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetDebts"];

    public class CreateDebtCommandHandler : IRequestHandler<CreateDebtCommand, CreatedDebtResponse>
    {
        private readonly IMapper _mapper;
        private readonly IDebtRepository _debtRepository;
        private readonly DebtBusinessRules _debtBusinessRules;

        public CreateDebtCommandHandler(IMapper mapper, IDebtRepository debtRepository,
                                         DebtBusinessRules debtBusinessRules)
        {
            _mapper = mapper;
            _debtRepository = debtRepository;
            _debtBusinessRules = debtBusinessRules;
        }

        public async Task<CreatedDebtResponse> Handle(CreateDebtCommand request, CancellationToken cancellationToken)
        {
            Debt debt = _mapper.Map<Debt>(request);

            await _debtRepository.AddAsync(debt);

            CreatedDebtResponse response = _mapper.Map<CreatedDebtResponse>(debt);
            return response;
        }
    }
}