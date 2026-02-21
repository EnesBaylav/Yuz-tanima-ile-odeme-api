using Application.Features.RealPersons.Constants;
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

namespace Application.Features.RealPersons.Commands.Delete;

public class DeleteRealPersonCommand : IRequest<DeletedRealPersonResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, RealPersonsOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetRealPersons"];

    public class DeleteRealPersonCommandHandler : IRequestHandler<DeleteRealPersonCommand, DeletedRealPersonResponse>
    {
        private readonly IMapper _mapper;
        private readonly IRealPersonRepository _realPersonRepository;
        private readonly RealPersonBusinessRules _realPersonBusinessRules;

        public DeleteRealPersonCommandHandler(IMapper mapper, IRealPersonRepository realPersonRepository,
                                         RealPersonBusinessRules realPersonBusinessRules)
        {
            _mapper = mapper;
            _realPersonRepository = realPersonRepository;
            _realPersonBusinessRules = realPersonBusinessRules;
        }

        public async Task<DeletedRealPersonResponse> Handle(DeleteRealPersonCommand request, CancellationToken cancellationToken)
        {
            RealPerson? realPerson = await _realPersonRepository.GetAsync(predicate: rp => rp.Id == request.Id, cancellationToken: cancellationToken);
            await _realPersonBusinessRules.RealPersonShouldExistWhenSelected(realPerson);

            await _realPersonRepository.DeleteAsync(realPerson!);

            DeletedRealPersonResponse response = _mapper.Map<DeletedRealPersonResponse>(realPerson);
            return response;
        }
    }
}