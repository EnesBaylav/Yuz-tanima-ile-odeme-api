using Application.Features.LegalPersons.Commands.Create;
using Application.Features.LegalPersons.Commands.Delete;
using Application.Features.LegalPersons.Commands.Update;
using Application.Features.LegalPersons.Queries.GetById;
using Application.Features.LegalPersons.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LegalPersonsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedLegalPersonResponse>> Add([FromBody] CreateLegalPersonCommand command)
    {
        CreatedLegalPersonResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedLegalPersonResponse>> Update([FromBody] UpdateLegalPersonCommand command)
    {
        UpdatedLegalPersonResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedLegalPersonResponse>> Delete([FromRoute] Guid id)
    {
        DeleteLegalPersonCommand command = new() { Id = id };

        DeletedLegalPersonResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdLegalPersonResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdLegalPersonQuery query = new() { Id = id };

        GetByIdLegalPersonResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListLegalPersonQuery>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListLegalPersonQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListLegalPersonListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}