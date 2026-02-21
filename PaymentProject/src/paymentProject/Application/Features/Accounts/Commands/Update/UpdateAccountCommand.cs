using Application.Features.Accounts.Constants;
using Application.Features.Accounts.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.Accounts.Constants.AccountsOperationClaims;

namespace Application.Features.Accounts.Commands.Update;

public class UpdateAccountCommand : IRequest<UpdatedAccountResponse>, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public Guid? RealPersonId { get; set; }
    public Guid? LegalPersonId { get; set; }
    public required Guid BranchId { get; set; }
    public required string AccountNumber { get; set; }
    public required string IBAN { get; set; }
    public required string Currency { get; set; }
    public required decimal AccountAmount { get; set; }
    public required string Country { get; set; }
    public required DateTime AccountOpenDate { get; set; }

    public string[] Roles => [Admin, Write, AccountsOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetAccounts"];

    public class UpdateAccountCommandHandler : IRequestHandler<UpdateAccountCommand, UpdatedAccountResponse>
    {
        private readonly IMapper _mapper;
        private readonly IAccountRepository _accountRepository;
        private readonly AccountBusinessRules _accountBusinessRules;

        public UpdateAccountCommandHandler(IMapper mapper, IAccountRepository accountRepository,
                                         AccountBusinessRules accountBusinessRules)
        {
            _mapper = mapper;
            _accountRepository = accountRepository;
            _accountBusinessRules = accountBusinessRules;
        }

        public async Task<UpdatedAccountResponse> Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
        {
            Account? account = await _accountRepository.GetAsync(predicate: a => a.Id == request.Id, cancellationToken: cancellationToken);
            await _accountBusinessRules.AccountShouldExistWhenSelected(account);
            account = _mapper.Map(request, account);

            await _accountRepository.UpdateAsync(account!);

            UpdatedAccountResponse response = _mapper.Map<UpdatedAccountResponse>(account);
            return response;
        }
    }
}