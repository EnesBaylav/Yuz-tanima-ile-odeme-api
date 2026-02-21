using Application.Features.Faces.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.Faces.Rules;

public class FaceBusinessRules : BaseBusinessRules
{
    private readonly IFaceRepository _faceRepository;
    private readonly ILocalizationService _localizationService;

    public FaceBusinessRules(IFaceRepository faceRepository, ILocalizationService localizationService)
    {
        _faceRepository = faceRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, FacesBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task FaceShouldExistWhenSelected(Face? face)
    {
        if (face == null)
            await throwBusinessException(FacesBusinessMessages.FaceNotExists);
    }

    public async Task FaceIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        Face? face = await _faceRepository.GetAsync(
            predicate: f => f.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await FaceShouldExistWhenSelected(face);
    }
}