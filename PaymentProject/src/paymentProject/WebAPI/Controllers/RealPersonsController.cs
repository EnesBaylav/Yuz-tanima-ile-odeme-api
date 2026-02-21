using Application.Features.RealPersons.Commands.Create;
using Application.Features.RealPersons.Commands.Delete;
using Application.Features.RealPersons.Commands.Update;
using Application.Features.RealPersons.Queries.GetById;
using Application.Features.RealPersons.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RealPersonsController : BaseController
{
    [HttpPost("Add")]
    public async Task<ActionResult<CreatedRealPersonResponse>> Add([FromBody] CreateRealPersonCommand command)
    {
        CreatedRealPersonResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<UpdatedRealPersonResponse>> Update([FromBody] UpdateRealPersonCommand command)
    {
        UpdatedRealPersonResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedRealPersonResponse>> Delete([FromRoute] Guid id)
    {
        DeleteRealPersonCommand command = new() { Id = id };

        DeletedRealPersonResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdRealPersonResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdRealPersonQuery query = new() { Id = id };

        GetByIdRealPersonResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet("GetList")]
    public async Task<ActionResult<GetListRealPersonQuery>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListRealPersonQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListRealPersonListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}