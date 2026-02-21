using Application.Features.Banks.Constants;
using Application.Features.Banks.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Banks.Commands.Delete;

public class DeleteBankCommand : IRequest<DeletedBankResponse>
{
    public Guid Id { get; set; }

    public class DeleteBankCommandHandler : IRequestHandler<DeleteBankCommand, DeletedBankResponse>
    {
        private readonly IMapper _mapper;
        private readonly IBankRepository _bankRepository;
        private readonly BankBusinessRules _bankBusinessRules;

        public DeleteBankCommandHandler(IMapper mapper, IBankRepository bankRepository,
                                         BankBusinessRules bankBusinessRules)
        {
            _mapper = mapper;
            _bankRepository = bankRepository;
            _bankBusinessRules = bankBusinessRules;
        }

        public async Task<DeletedBankResponse> Handle(DeleteBankCommand request, CancellationToken cancellationToken)
        {
            Bank? bank = await _bankRepository.GetAsync(predicate: b => b.Id == request.Id, cancellationToken: cancellationToken);
            await _bankBusinessRules.BankShouldExistWhenSelected(bank);

            await _bankRepository.DeleteAsync(bank!);

            DeletedBankResponse response = _mapper.Map<DeletedBankResponse>(bank);
            return response;
        }
    }
}