using Application.Features.Cards.Commands.Create;
using Application.Features.Cards.Commands.Delete;
using Application.Features.Cards.Commands.Update;
using Application.Features.Cards.Queries.GetById;
using Application.Features.Cards.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CardsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedCardResponse>> Add([FromBody] CreateCardCommand command)
    {
        CreatedCardResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedCardResponse>> Update([FromBody] UpdateCardCommand command)
    {
        UpdatedCardResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedCardResponse>> Delete([FromRoute] Guid id)
    {
        DeleteCardCommand command = new() { Id = id };

        DeletedCardResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdCardResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdCardQuery query = new() { Id = id };

        GetByIdCardResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListCardQuery>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListCardQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListCardListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}