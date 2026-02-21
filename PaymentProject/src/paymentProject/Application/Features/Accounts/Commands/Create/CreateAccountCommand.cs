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
using Application.Services.Accounts;

namespace Application.Features.Accounts.Commands.Create;

public class CreateAccountCommand : IRequest<CreatedAccountResponse>, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid? RealPersonId { get; set; }
    public Guid? LegalPersonId { get; set; }
    public required Guid BranchId { get; set; }
    public required string? AccountNumber { get; set; }
    public required string? IBAN { get; set; }
    public required string Currency { get; set; }
    public required decimal AccountAmount { get; set; }
    public required string Country { get; set; }
    public required DateTime AccountOpenDate { get; set; }

    public string[] Roles => [Admin, Write, AccountsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetAccounts"];

    public class CreateAccountCommandHandler : IRequestHandler<CreateAccountCommand, CreatedAccountResponse>
    {
        private readonly IMapper _mapper;
        private readonly IAccountRepository _accountRepository;
        private readonly AccountBusinessRules _accountBusinessRules;
        private readonly IAccountService _accountService;

        public CreateAccountCommandHandler(IMapper mapper, IAccountRepository accountRepository,
                                         AccountBusinessRules accountBusinessRules,IAccountService accountService)
        {
            _mapper = mapper;
            _accountRepository = accountRepository;
            _accountBusinessRules = accountBusinessRules;
            _accountService = accountService;
        }

        public async Task<CreatedAccountResponse> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {
            Account account = _mapper.Map<Account>(request);

            await _accountRepository.AddAsync(await _accountService.CreateIBAN(account));

            CreatedAccountResponse response = _mapper.Map<CreatedAccountResponse>(account);
            return response;
        }
    }
}