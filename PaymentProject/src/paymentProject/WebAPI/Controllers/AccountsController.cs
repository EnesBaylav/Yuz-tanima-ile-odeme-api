using Application.Features.Accounts.Commands.Create;
using Application.Features.Accounts.Commands.Delete;
using Application.Features.Accounts.Commands.Update;
using Application.Features.Accounts.Queries.GetById;
using Application.Features.Accounts.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AccountsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedAccountResponse>> Add([FromBody] CreateAccountCommand command)
    {
        CreatedAccountResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedAccountResponse>> Update([FromBody] UpdateAccountCommand command)
    {
        UpdatedAccountResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedAccountResponse>> Delete([FromRoute] Guid id)
    {
        DeleteAccountCommand command = new() { Id = id };

        DeletedAccountResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdAccountResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdAccountQuery query = new() { Id = id };

        GetByIdAccountResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListAccountQuery>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListAccountQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListAccountListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}