using Application.Features.Banks.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.Banks.Rules;

public class BankBusinessRules : BaseBusinessRules
{
    private readonly IBankRepository _bankRepository;
    private readonly ILocalizationService _localizationService;

    public BankBusinessRules(IBankRepository bankRepository, ILocalizationService localizationService)
    {
        _bankRepository = bankRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, BanksBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task BankShouldExistWhenSelected(Bank? bank)
    {
        if (bank == null)
            await throwBusinessException(BanksBusinessMessages.BankNotExists);
    }

    public async Task BankIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        Bank? bank = await _bankRepository.GetAsync(
            predicate: b => b.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await BankShouldExistWhenSelected(bank);
    }
}