using Application.Features.RealPersons.Constants;
using Application.Features.RealPersons.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.RealPersons.Constants.RealPersonsOperationClaims;

namespace Application.Features.RealPersons.Queries.GetById;

public class GetByIdRealPersonQuery : IRequest<GetByIdRealPersonResponse>
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdRealPersonQueryHandler : IRequestHandler<GetByIdRealPersonQuery, GetByIdRealPersonResponse>
    {
        private readonly IMapper _mapper;
        private readonly IRealPersonRepository _realPersonRepository;
        private readonly RealPersonBusinessRules _realPersonBusinessRules;

        public GetByIdRealPersonQueryHandler(IMapper mapper, IRealPersonRepository realPersonRepository, RealPersonBusinessRules realPersonBusinessRules)
        {
            _mapper = mapper;
            _realPersonRepository = realPersonRepository;
            _realPersonBusinessRules = realPersonBusinessRules;
        }

        public async Task<GetByIdRealPersonResponse> Handle(GetByIdRealPersonQuery request, CancellationToken cancellationToken)
        {
            RealPerson? realPerson = await _realPersonRepository.GetAsync(predicate: rp => rp.Id == request.Id, cancellationToken: cancellationToken);
            await _realPersonBusinessRules.RealPersonShouldExistWhenSelected(realPerson);

            GetByIdRealPersonResponse response = _mapper.Map<GetByIdRealPersonResponse>(realPerson);
            return response;
        }
    }
}