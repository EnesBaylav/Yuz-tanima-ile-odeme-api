using Application.Features.RealPersons.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.RealPersons.Rules;

public class RealPersonBusinessRules : BaseBusinessRules
{
    private readonly IRealPersonRepository _realPersonRepository;
    private readonly ILocalizationService _localizationService;

    public RealPersonBusinessRules(IRealPersonRepository realPersonRepository, ILocalizationService localizationService)
    {
        _realPersonRepository = realPersonRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, RealPersonsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task RealPersonShouldExistWhenSelected(RealPerson? realPerson)
    {
        if (realPerson == null)
            await throwBusinessException(RealPersonsBusinessMessages.RealPersonNotExists);
    }

    public async Task RealPersonIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        RealPerson? realPerson = await _realPersonRepository.GetAsync(
            predicate: rp => rp.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await RealPersonShouldExistWhenSelected(realPerson);
    }
    public async Task IsSameIdentityNumber(RealPerson realPerson)
    {
        var real = await _realPersonRepository.GetAsync(r => r.IdentityNumber == realPerson.IdentityNumber);
        if (real != null)
        {
            await throwBusinessException(RealPersonsBusinessMessages.SameIdentiyNumber);
        }
    }
}