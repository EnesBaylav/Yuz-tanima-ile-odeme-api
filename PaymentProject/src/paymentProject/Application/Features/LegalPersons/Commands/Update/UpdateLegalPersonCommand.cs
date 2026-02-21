using Application.Features.LegalPersons.Constants;
using Application.Features.LegalPersons.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.LegalPersons.Constants.LegalPersonsOperationClaims;

namespace Application.Features.LegalPersons.Commands.Update;

public class UpdateLegalPersonCommand : IRequest<UpdatedLegalPersonResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid CardId { get; set; }
    public required string CompanyName { get; set; }
    public required string TaxNumber { get; set; }
    public required string Adress { get; set; }
    public required string Email { get; set; }
    public required string BankName { get; set; }
    public required string BranchName { get; set; }
    public required DateTime AccountOpenDate { get; set; }
    public required string AccountPassword { get; set; }
    public required decimal AccountAmount { get; set; }
    public required string Currency { get; set; }
    public required string BranchNumber { get; set; }
    public required string BankNumber { get; set; }
    public required string AccountNumber { get; set; }
    public required string İBAN { get; set; }
    public required string Title { get; set; }

    public string[] Roles => [Admin, Write, LegalPersonsOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetLegalPersons"];

    public class UpdateLegalPersonCommandHandler : IRequestHandler<UpdateLegalPersonCommand, UpdatedLegalPersonResponse>
    {
        private readonly IMapper _mapper;
        private readonly ILegalPersonRepository _legalPersonRepository;
        private readonly LegalPersonBusinessRules _legalPersonBusinessRules;

        public UpdateLegalPersonCommandHandler(IMapper mapper, ILegalPersonRepository legalPersonRepository,
                                         LegalPersonBusinessRules legalPersonBusinessRules)
        {
            _mapper = mapper;
            _legalPersonRepository = legalPersonRepository;
            _legalPersonBusinessRules = legalPersonBusinessRules;
        }

        public async Task<UpdatedLegalPersonResponse> Handle(UpdateLegalPersonCommand request, CancellationToken cancellationToken)
        {
            LegalPerson? legalPerson = await _legalPersonRepository.GetAsync(predicate: lp => lp.Id == request.Id, cancellationToken: cancellationToken);
            await _legalPersonBusinessRules.LegalPersonShouldExistWhenSelected(legalPerson);
            legalPerson = _mapper.Map(request, legalPerson);

            await _legalPersonRepository.UpdateAsync(legalPerson!);

            UpdatedLegalPersonResponse response = _mapper.Map<UpdatedLegalPersonResponse>(legalPerson);
            return response;
        }
    }
}