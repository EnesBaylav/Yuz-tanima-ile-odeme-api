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

namespace Application.Features.LegalPersons.Commands.Create;

public class CreateLegalPersonCommand : IRequest<CreatedLegalPersonResponse>, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required string CompanyName { get; set; }
    public required string TaxNumber { get; set; }
    public required string Adress { get; set; }
    public required string Email { get; set; }
    public required string Title { get; set; }
    public required string Sector { get; set; }

    public string[] Roles => [Admin, Write, LegalPersonsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetLegalPersons"];

    public class CreateLegalPersonCommandHandler : IRequestHandler<CreateLegalPersonCommand, CreatedLegalPersonResponse>
    {
        private readonly IMapper _mapper;
        private readonly ILegalPersonRepository _legalPersonRepository;
        private readonly LegalPersonBusinessRules _legalPersonBusinessRules;

        public CreateLegalPersonCommandHandler(IMapper mapper, ILegalPersonRepository legalPersonRepository,
                                         LegalPersonBusinessRules legalPersonBusinessRules)
        {
            _mapper = mapper;
            _legalPersonRepository = legalPersonRepository;
            _legalPersonBusinessRules = legalPersonBusinessRules;
        }

        public async Task<CreatedLegalPersonResponse> Handle(CreateLegalPersonCommand request, CancellationToken cancellationToken)
        {
            LegalPerson legalPerson = _mapper.Map<LegalPerson>(request);

            await _legalPersonRepository.AddAsync(legalPerson);

            CreatedLegalPersonResponse response = _mapper.Map<CreatedLegalPersonResponse>(legalPerson);
            return response;
        }
    }
}