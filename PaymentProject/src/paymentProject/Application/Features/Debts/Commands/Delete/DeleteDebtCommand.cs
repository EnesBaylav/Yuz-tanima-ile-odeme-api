using Application.Features.Debts.Constants;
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

namespace Application.Features.Debts.Commands.Delete;

public class DeleteDebtCommand : IRequest<DeletedDebtResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, DebtsOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetDebts"];

    public class DeleteDebtCommandHandler : IRequestHandler<DeleteDebtCommand, DeletedDebtResponse>
    {
        private readonly IMapper _mapper;
        private readonly IDebtRepository _debtRepository;
        private readonly DebtBusinessRules _debtBusinessRules;

        public DeleteDebtCommandHandler(IMapper mapper, IDebtRepository debtRepository,
                                         DebtBusinessRules debtBusinessRules)
        {
            _mapper = mapper;
            _debtRepository = debtRepository;
            _debtBusinessRules = debtBusinessRules;
        }

        public async Task<DeletedDebtResponse> Handle(DeleteDebtCommand request, CancellationToken cancellationToken)
        {
            Debt? debt = await _debtRepository.GetAsync(predicate: d => d.Id == request.Id, cancellationToken: cancellationToken);
            await _debtBusinessRules.DebtShouldExistWhenSelected(debt);

            await _debtRepository.DeleteAsync(debt!);

            DeletedDebtResponse response = _mapper.Map<DeletedDebtResponse>(debt);
            return response;
        }
    }
}