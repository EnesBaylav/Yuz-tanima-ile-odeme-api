using Application.Features.LegalPersons.Constants;
using Application.Features.LegalPersons.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.LegalPersons.Constants.LegalPersonsOperationClaims;

namespace Application.Features.LegalPersons.Queries.GetById;

public class GetByIdLegalPersonQuery : IRequest<GetByIdLegalPersonResponse>
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdLegalPersonQueryHandler : IRequestHandler<GetByIdLegalPersonQuery, GetByIdLegalPersonResponse>
    {
        private readonly IMapper _mapper;
        private readonly ILegalPersonRepository _legalPersonRepository;
        private readonly LegalPersonBusinessRules _legalPersonBusinessRules;

        public GetByIdLegalPersonQueryHandler(IMapper mapper, ILegalPersonRepository legalPersonRepository, LegalPersonBusinessRules legalPersonBusinessRules)
        {
            _mapper = mapper;
            _legalPersonRepository = legalPersonRepository;
            _legalPersonBusinessRules = legalPersonBusinessRules;
        }

        public async Task<GetByIdLegalPersonResponse> Handle(GetByIdLegalPersonQuery request, CancellationToken cancellationToken)
        {
            LegalPerson? legalPerson = await _legalPersonRepository.GetAsync(predicate: lp => lp.Id == request.Id, cancellationToken: cancellationToken);
            await _legalPersonBusinessRules.LegalPersonShouldExistWhenSelected(legalPerson);

            GetByIdLegalPersonResponse response = _mapper.Map<GetByIdLegalPersonResponse>(legalPerson);
            return response;
        }
    }
}