using Application.Features.LegalPersons.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.LegalPersons.Rules;

public class LegalPersonBusinessRules : BaseBusinessRules
{
    private readonly ILegalPersonRepository _legalPersonRepository;
    private readonly ILocalizationService _localizationService;

    public LegalPersonBusinessRules(ILegalPersonRepository legalPersonRepository, ILocalizationService localizationService)
    {
        _legalPersonRepository = legalPersonRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, LegalPersonsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task LegalPersonShouldExistWhenSelected(LegalPerson? legalPerson)
    {
        if (legalPerson == null)
            await throwBusinessException(LegalPersonsBusinessMessages.LegalPersonNotExists);
    }

    public async Task LegalPersonIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        LegalPerson? legalPerson = await _legalPersonRepository.GetAsync(
            predicate: lp => lp.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await LegalPersonShouldExistWhenSelected(legalPerson);
    }
}