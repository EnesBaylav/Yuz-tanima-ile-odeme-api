using Application.Features.Faces.Commands.Create;
using Application.Features.Faces.Commands.Delete;
using Application.Features.Faces.Commands.Update;
using Application.Features.Faces.Queries.GetById;
using Application.Features.Faces.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;
using Application.Services.Faces;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FacesController : BaseController
{
    private readonly IFaceService _faceService;
    public FacesController(IFaceService faceService)
    {
        _faceService = faceService;
    }

    [HttpPost("FaceAdd")]
    public async Task<ActionResult<CreatedFaceResponse>> Add([FromForm] IFormFile file,[FromForm] CreateFaceCommand command)
    {

        using var memoryStream = new MemoryStream();

        await file.CopyToAsync(memoryStream);
        command.FaceImage = memoryStream.ToArray();
        byte[] faceEncoding = await _faceService.GenerateFaceEncoding(memoryStream.ToArray());

        command.FaceEncoding = faceEncoding;
        CreatedFaceResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedFaceResponse>> Update([FromBody] UpdateFaceCommand command)
    {
        UpdatedFaceResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedFaceResponse>> Delete([FromRoute] Guid id)
    {
        DeleteFaceCommand command = new() { Id = id };

        DeletedFaceResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdFaceResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdFaceQuery query = new() { Id = id };

        GetByIdFaceResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet("GetAllFace")]
    public async Task<ActionResult<GetListFaceQuery>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListFaceQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListFaceListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}