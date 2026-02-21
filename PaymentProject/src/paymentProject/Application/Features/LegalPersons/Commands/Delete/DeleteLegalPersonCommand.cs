using Application.Features.LegalPersons.Constants;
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

namespace Application.Features.LegalPersons.Commands.Delete;

public class DeleteLegalPersonCommand : IRequest<DeletedLegalPersonResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, LegalPersonsOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetLegalPersons"];

    public class DeleteLegalPersonCommandHandler : IRequestHandler<DeleteLegalPersonCommand, DeletedLegalPersonResponse>
    {
        private readonly IMapper _mapper;
        private readonly ILegalPersonRepository _legalPersonRepository;
        private readonly LegalPersonBusinessRules _legalPersonBusinessRules;

        public DeleteLegalPersonCommandHandler(IMapper mapper, ILegalPersonRepository legalPersonRepository,
                                         LegalPersonBusinessRules legalPersonBusinessRules)
        {
            _mapper = mapper;
            _legalPersonRepository = legalPersonRepository;
            _legalPersonBusinessRules = legalPersonBusinessRules;
        }

        public async Task<DeletedLegalPersonResponse> Handle(DeleteLegalPersonCommand request, CancellationToken cancellationToken)
        {
            LegalPerson? legalPerson = await _legalPersonRepository.GetAsync(predicate: lp => lp.Id == request.Id, cancellationToken: cancellationToken);
            await _legalPersonBusinessRules.LegalPersonShouldExistWhenSelected(legalPerson);

            await _legalPersonRepository.DeleteAsync(legalPerson!);

            DeletedLegalPersonResponse response = _mapper.Map<DeletedLegalPersonResponse>(legalPerson);
            return response;
        }
    }
}