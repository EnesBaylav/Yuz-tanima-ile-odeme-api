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

namespace Application.Features.RealPersons.Commands.Update;

public class UpdateRealPersonCommand : IRequest<UpdatedRealPersonResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid CardId { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string IdentityNumber { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Adress { get; set; }
    public required string Email { get; set; }
    public required string BirthDate { get; set; }
    public required string BankName { get; set; }
    public required string BranchName { get; set; }
    public required DateTime AccountOpenDate { get; set; }
    public required string AccountPassword { get; set; }
    public required string BranchNumber { get; set; }
    public required string BankNumber { get; set; }
    public required string AccountNumber { get; set; }
    public required string İBAN { get; set; }
    public required string Currency { get; set; }

    public string[] Roles => [Admin, Write, RealPersonsOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetRealPersons"];

    public class UpdateRealPersonCommandHandler : IRequestHandler<UpdateRealPersonCommand, UpdatedRealPersonResponse>
    {
        private readonly IMapper _mapper;
        private readonly IRealPersonRepository _realPersonRepository;
        private readonly RealPersonBusinessRules _realPersonBusinessRules;

        public UpdateRealPersonCommandHandler(IMapper mapper, IRealPersonRepository realPersonRepository,
                                         RealPersonBusinessRules realPersonBusinessRules)
        {
            _mapper = mapper;
            _realPersonRepository = realPersonRepository;
            _realPersonBusinessRules = realPersonBusinessRules;
        }

        public async Task<UpdatedRealPersonResponse> Handle(UpdateRealPersonCommand request, CancellationToken cancellationToken)
        {
            RealPerson? realPerson = await _realPersonRepository.GetAsync(predicate: rp => rp.Id == request.Id, cancellationToken: cancellationToken);
            await _realPersonBusinessRules.RealPersonShouldExistWhenSelected(realPerson);
            realPerson = _mapper.Map(request, realPerson);

            await _realPersonRepository.UpdateAsync(realPerson!);

            UpdatedRealPersonResponse response = _mapper.Map<UpdatedRealPersonResponse>(realPerson);
            return response;
        }
    }
}