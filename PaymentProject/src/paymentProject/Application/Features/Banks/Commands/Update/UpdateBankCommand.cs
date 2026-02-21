using Application.Features.Banks.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Banks.Commands.Update;

public class UpdateBankCommand : IRequest<UpdatedBankResponse>
{
    public Guid Id { get; set; }
    public required string BankName { get; set; }
    public required string BankAdress { get; set; }
    public required string BankNumber { get; set; }

    public class UpdateBankCommandHandler : IRequestHandler<UpdateBankCommand, UpdatedBankResponse>
    {
        private readonly IMapper _mapper;
        private readonly IBankRepository _bankRepository;
        private readonly BankBusinessRules _bankBusinessRules;

        public UpdateBankCommandHandler(IMapper mapper, IBankRepository bankRepository,
                                         BankBusinessRules bankBusinessRules)
        {
            _mapper = mapper;
            _bankRepository = bankRepository;
            _bankBusinessRules = bankBusinessRules;
        }

        public async Task<UpdatedBankResponse> Handle(UpdateBankCommand request, CancellationToken cancellationToken)
        {
            Bank? bank = await _bankRepository.GetAsync(predicate: b => b.Id == request.Id, cancellationToken: cancellationToken);
            await _bankBusinessRules.BankShouldExistWhenSelected(bank);
            bank = _mapper.Map(request, bank);

            await _bankRepository.UpdateAsync(bank!);

            UpdatedBankResponse response = _mapper.Map<UpdatedBankResponse>(bank);
            return response;
        }
    }
}