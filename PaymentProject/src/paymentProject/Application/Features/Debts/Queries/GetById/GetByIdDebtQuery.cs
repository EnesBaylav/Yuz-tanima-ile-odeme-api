using Application.Features.Debts.Constants;
using Application.Features.Debts.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.Debts.Constants.DebtsOperationClaims;

namespace Application.Features.Debts.Queries.GetById;

public class GetByIdDebtQuery : IRequest<GetByIdDebtResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdDebtQueryHandler : IRequestHandler<GetByIdDebtQuery, GetByIdDebtResponse>
    {
        private readonly IMapper _mapper;
        private readonly IDebtRepository _debtRepository;
        private readonly DebtBusinessRules _debtBusinessRules;

        public GetByIdDebtQueryHandler(IMapper mapper, IDebtRepository debtRepository, DebtBusinessRules debtBusinessRules)
        {
            _mapper = mapper;
            _debtRepository = debtRepository;
            _debtBusinessRules = debtBusinessRules;
        }

        public async Task<GetByIdDebtResponse> Handle(GetByIdDebtQuery request, CancellationToken cancellationToken)
        {
            Debt? debt = await _debtRepository.GetAsync(predicate: d => d.Id == request.Id, cancellationToken: cancellationToken);
            await _debtBusinessRules.DebtShouldExistWhenSelected(debt);

            GetByIdDebtResponse response = _mapper.Map<GetByIdDebtResponse>(debt);
            return response;
        }
    }
}