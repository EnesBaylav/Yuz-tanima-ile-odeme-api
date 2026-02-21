using Application.Features.Debts.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.Debts.Rules;

public class DebtBusinessRules : BaseBusinessRules
{
    private readonly IDebtRepository _debtRepository;
    private readonly ILocalizationService _localizationService;

    public DebtBusinessRules(IDebtRepository debtRepository, ILocalizationService localizationService)
    {
        _debtRepository = debtRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, DebtsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task DebtShouldExistWhenSelected(Debt? debt)
    {
        if (debt == null)
            await throwBusinessException(DebtsBusinessMessages.DebtNotExists);
    }

    public async Task DebtIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        Debt? debt = await _debtRepository.GetAsync(
            predicate: d => d.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await DebtShouldExistWhenSelected(debt);
    }
}