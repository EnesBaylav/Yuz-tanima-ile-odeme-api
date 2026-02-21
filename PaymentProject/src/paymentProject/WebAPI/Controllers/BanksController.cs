using Application.Features.Banks.Commands.Create;
using Application.Features.Banks.Commands.Delete;
using Application.Features.Banks.Commands.Update;
using Application.Features.Banks.Queries.GetById;
using Application.Features.Banks.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BanksController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedBankResponse>> Add([FromBody] CreateBankCommand command)
    {
        CreatedBankResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedBankResponse>> Update([FromBody] UpdateBankCommand command)
    {
        UpdatedBankResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedBankResponse>> Delete([FromRoute] Guid id)
    {
        DeleteBankCommand command = new() { Id = id };

        DeletedBankResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdBankResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdBankQuery query = new() { Id = id };

        GetByIdBankResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListBankQuery>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListBankQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListBankListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}