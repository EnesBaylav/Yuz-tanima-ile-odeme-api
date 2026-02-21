using Application.Features.RealPersons.Constants;
using Application.Features.RealPersons.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.RealPersons.Constants.RealPersonsOperationClaims;
using Application.Services.RealPersons;

namespace Application.Features.RealPersons.Commands.Create;

public class CreateRealPersonCommand : IRequest<CreatedRealPersonResponse>, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string IdentityNumber { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Adress { get; set; }
    public required string Email { get; set; }
    public required string BirthDate { get; set; }
    public string[] Roles => [Admin, Write, RealPersonsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetRealPersons"];

    public class CreateRealPersonCommandHandler : IRequestHandler<CreateRealPersonCommand, CreatedRealPersonResponse>
    {
        private readonly IRealPersonService _realPersonService;
        private readonly IMapper _mapper;
        private readonly IRealPersonRepository _realPersonRepository;
        private readonly RealPersonBusinessRules _realPersonBusinessRules;

        public CreateRealPersonCommandHandler(IMapper mapper, IRealPersonRepository realPersonRepository,
                                         RealPersonBusinessRules realPersonBusinessRules, IRealPersonService realPersonService)
        {
            _realPersonService = realPersonService;
            _mapper = mapper;
            _realPersonRepository = realPersonRepository;
            _realPersonBusinessRules = realPersonBusinessRules;
        }

        public async Task<CreatedRealPersonResponse> Handle(CreateRealPersonCommand request, CancellationToken cancellationToken)
        {
            RealPerson realPerson = _mapper.Map<RealPerson>(request);
            await _realPersonBusinessRules.IsSameIdentityNumber(realPerson);
            await _realPersonRepository.AddAsync(realPerson);

            CreatedRealPersonResponse response = _mapper.Map<CreatedRealPersonResponse>(realPerson);
            return response;
        }
    }
}