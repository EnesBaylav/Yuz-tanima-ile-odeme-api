using Application.Features.Payments.Commands.Create;
using Application.Features.Payments.Commands.Delete;
using Application.Features.Payments.Commands.Update;
using Application.Features.Payments.Queries.GetById;
using Application.Features.Payments.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;
using Application.Services.Payments;
using Application.Services.Faces;
using Domain.Entities;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentsController : BaseController
{

    private readonly IPaymentService _paymentService;
    private readonly IFaceService _faceService;


    public PaymentsController(IPaymentService paymentService,IFaceService faceService)
    {
        
        _paymentService = paymentService; 
        _faceService = faceService;
          
    }

    [HttpPost("Add")]
    public async Task<ActionResult<CreatedPaymentResponse>> Add([FromBody] CreatePaymentCommand command)
    {
        if (command.CardNumber == null && command.SenderAccount == null)
        {
            var card = await _faceService.StartFaceRecognitionAsync1(15); // 10 saniye boyunca yüz tanýma sürecini baþlatýr

            command.CardNumber = card.CardNumber;
            var payment = await _paymentService.PaymentEdit1(command);
            command.SenderAccount= payment.SenderAccount;
        }
        if (command.Password == null && command.CardNumber !=null)
        {
            //string password = await _paymentService.PasswordRead();
            var payment = await _paymentService.PaymentEdit1(command);
            //command.Password = password;
            command.SenderAccount = payment.SenderAccount;
        }

        CreatedPaymentResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<UpdatedPaymentResponse>> Update([FromBody] UpdatePaymentCommand command)
    {
        UpdatedPaymentResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedPaymentResponse>> Delete([FromRoute] Guid id)
    {
        DeletePaymentCommand command = new() { Id = id };

        DeletedPaymentResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdPaymentResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdPaymentQuery query = new() { Id = id };

        GetByIdPaymentResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet("GetList")]
    public async Task<ActionResult<GetListPaymentQuery>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListPaymentQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListPaymentListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}