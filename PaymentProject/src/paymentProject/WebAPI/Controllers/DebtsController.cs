using Application.Features.Debts.Commands.Create;
using Application.Features.Debts.Commands.Delete;
using Application.Features.Debts.Commands.Update;
using Application.Features.Debts.Queries.GetById;
using Application.Features.Debts.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DebtsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedDebtResponse>> Add([FromBody] CreateDebtCommand command)
    {
        CreatedDebtResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedDebtResponse>> Update([FromBody] UpdateDebtCommand command)
    {
        UpdatedDebtResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedDebtResponse>> Delete([FromRoute] Guid id)
    {
        DeleteDebtCommand command = new() { Id = id };

        DeletedDebtResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdDebtResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdDebtQuery query = new() { Id = id };

        GetByIdDebtResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListDebtQuery>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListDebtQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListDebtListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}