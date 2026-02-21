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

namespace Application.Features.Debts.Commands.Update;

public class UpdateDebtCommand : IRequest<UpdatedDebtResponse>, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid CardId { get; set; }
    public required decimal CreditDebt { get; set; }
    public required decimal InterestRate { get; set; }
    public required DateTime StatementDate { get; set; }
    public required DateTime LastPaymentTime { get; set; }
    public required decimal DelayInterest { get; set; }
    public required decimal MinimumAmount { get; set; }
    public required Boolean IsLastPayment { get; set; }

    public string[] Roles => [Admin, Write, DebtsOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetDebts"];

    public class UpdateDebtCommandHandler : IRequestHandler<UpdateDebtCommand, UpdatedDebtResponse>
    {
        private readonly IMapper _mapper;
        private readonly IDebtRepository _debtRepository;
        private readonly DebtBusinessRules _debtBusinessRules;

        public UpdateDebtCommandHandler(IMapper mapper, IDebtRepository debtRepository,
                                         DebtBusinessRules debtBusinessRules)
        {
            _mapper = mapper;
            _debtRepository = debtRepository;
            _debtBusinessRules = debtBusinessRules;
        }

        public async Task<UpdatedDebtResponse> Handle(UpdateDebtCommand request, CancellationToken cancellationToken)
        {
            Debt? debt = await _debtRepository.GetAsync(predicate: d => d.Id == request.Id, cancellationToken: cancellationToken);
            await _debtBusinessRules.DebtShouldExistWhenSelected(debt);
            debt = _mapper.Map(request, debt);

            await _debtRepository.UpdateAsync(debt!);

            UpdatedDebtResponse response = _mapper.Map<UpdatedDebtResponse>(debt);
            return response;
        }
    }
}