using Application.Features.Payments.Constants;
using Application.Features.Payments.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.Payments.Constants.PaymentsOperationClaims;
using Application.Services.Payments;

namespace Application.Features.Payments.Commands.Create;

public class CreatePaymentCommand : IRequest<CreatedPaymentResponse>, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    // ISecuredRequest
    //public required Guid SenderId { get; set; }
    //public required Guid RecipientId { get; set; }
    public required string? SenderAccount { get; set; }
    public required string RecipientAccount { get; set; }
    //public required DateTime PaymentTime { get; set; }
    public required decimal PaymentTotal { get; set; }
    //public required string Currency { get; set; }
    public required string PaymentStatus { get; set; }
    public required string Explanation { get; set; }
    public required string PaymentType { get; set; }
    public required string? CardNumber { get; set; }
    public required string? Password { get; set; }

    public string[] Roles => [Admin, Write, PaymentsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetPayments"];

    public class CreatePaymentCommandHandler : IRequestHandler<CreatePaymentCommand, CreatedPaymentResponse>
    {
        private readonly IPaymentService _paymentService;
        private readonly IMapper _mapper;
        private readonly IPaymentRepository _paymentRepository;
        private readonly PaymentBusinessRules _paymentBusinessRules;

        public CreatePaymentCommandHandler(IMapper mapper, IPaymentRepository paymentRepository,
                                         PaymentBusinessRules paymentBusinessRules,IPaymentService paymentService )
        {
            _paymentService = paymentService;
            _mapper = mapper;
            _paymentRepository = paymentRepository;
            _paymentBusinessRules = paymentBusinessRules;
        }

        public async Task<CreatedPaymentResponse> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
        {
            
            Payment payment = _mapper.Map<Payment>(request);

            //await _paymentBusinessRules.IBANControl(payment);
            //await  _paymentBusinessRules.CardNumberControl(payment);
            await _paymentBusinessRules.PasswordControl(payment);
            //await _paymentBusinessRules.AmountControl(payment);

            //await _paymentService.Paymented(await _paymentBusinessRules.PaymentEdit(payment));       
            await _paymentService.Paymented(payment);
            await _paymentRepository.AddAsync(payment);
            

            CreatedPaymentResponse response = _mapper.Map<CreatedPaymentResponse>(payment);
            return response;
        }
    }
}