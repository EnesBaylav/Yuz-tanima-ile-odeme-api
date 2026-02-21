using Application.Features.Payments.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;
using static Nest.JoinField;
using System.Numerics;
using Org.BouncyCastle.Asn1.X509;
using System.Runtime.CompilerServices;
using System.Security.Principal;

namespace Application.Features.Payments.Rules;

public class PaymentBusinessRules : BaseBusinessRules
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly ILocalizationService _localizationService;
    private readonly IRealPersonRepository _realPersonRepository;
    private readonly ILegalPersonRepository _legalPersonRepository;
    private readonly ICardRepository _cardRepository;
    private readonly IAccountRepository _accountRepository;

    public PaymentBusinessRules(IPaymentRepository paymentRepository, ILocalizationService localizationService, IRealPersonRepository realPersonRepository, ILegalPersonRepository legalPersonRepository, IAccountRepository accountRepository,ICardRepository cardRepository)
    {
        _realPersonRepository = realPersonRepository;
        _legalPersonRepository = legalPersonRepository;
        _paymentRepository = paymentRepository;
        _localizationService = localizationService;
        _accountRepository = accountRepository;
        _cardRepository = cardRepository;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, PaymentsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task PaymentShouldExistWhenSelected(Payment? payment)
    {
        if (payment == null)
            await throwBusinessException(PaymentsBusinessMessages.PaymentNotExists);
    }

    public async Task PaymentIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        Payment? payment = await _paymentRepository.GetAsync(
            predicate: p => p.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await PaymentShouldExistWhenSelected(payment);
    }

    public async Task IBANControl(Payment payment)
    {

        var paymentedited = await PaymentEdit(payment);
        if (paymentedited.SenderAccount == null)
        {
            await throwBusinessException(PaymentsBusinessMessages.NullSenderAccount);
        }
        if (paymentedited.SenderAccount == payment.RecipientAccount)
        {
            await throwBusinessException(PaymentsBusinessMessages.SameAccount);
        }
        int remainder = Mod97(Edited(paymentedited.SenderAccount));
        if (remainder != 1)
        {
            await throwBusinessException(PaymentsBusinessMessages.SenderIBANInvalid);
        }
        if (payment.RecipientAccount==null)
        {
            await throwBusinessException(PaymentsBusinessMessages.NullRecipientAccount);
        }
        int remainder1 = Mod97(Edited(payment.RecipientAccount));
        if (remainder1 != 1)
        {
            await throwBusinessException(PaymentsBusinessMessages.RecipientIBANInvalid);
        }
    }
    public string Converted(char number)
    {

        if (number == 'T')
        {
            string country1 = "29";
            return country1;
        }
        if (number == 'R')
        {
            string country2 = "27";
            return country2;
        }
        if (number == 'A')
        {
            string country2 = "10";
            return country2;
        }
        if (number == 'Z')
        {
            string country2 = "35";
            return country2;
        }
        return "";
    }
    public string Edited(string iban)
    {
        
        int i = 0;
        string numbers = "";
        string iban1 = "";
        string country = "";
        string code = "";
        foreach (var number in iban)
        {
            if (i <= 1)
            {

                country = country + Converted(number);
            }
            if (i > 1 && i < 4)
            {
                numbers = numbers + number;
            }

            if (i >= 4)
            {
                iban1 = iban1 + number;
            }
            i++;
        }
        code = iban1 + country + numbers;
        return code;
    }
    public int Mod97(string iban)
    {
        
        int remainder = 0;
        foreach (char number in iban)
        {
            int numberValue = number - '0';
            remainder = (remainder * 10 + numberValue) % 97;

        }
        return remainder;
    }

    public async Task AmountControl(Payment payment)
    {
        
        var SenderAccount = await _accountRepository.GetAsync(r => r.IBAN == payment.SenderAccount);
        //var LegalSenderAccount = await _accountRepository.GetAsync(l => l.IBAN == payment.SenderAccount);
        if (SenderAccount == null || SenderAccount.AccountAmount <= 0 || payment.PaymentTotal>SenderAccount.AccountAmount)
        {
            await throwBusinessException(PaymentsBusinessMessages.SenderAccountNotFunds);
        }

    }
    public async Task CardNumberControl(Payment payment)
    {
        // x deðerlerinin toplamý
        int sum = 0;
        // y deðerlerinin toplamý
        int sum1 = 0;
        int i = 1;
        int control = 0;
        int total = 0;
        if (payment.CardNumber != null)
        {
            foreach (var number in payment.CardNumber.Reverse())
            {

                if (i == 1)
                {
                    int numberValue = number - '0';
                    control = numberValue;
                }
                else
                {
                    if (i % 2 == 0)
                    {
                        int numberValue = number - '0';
                        int number1 = numberValue * 2;

                        if (number1.ToString().Length == 2)
                        {
                            sum = sum + (number1 % 10) + 1;
                        }
                        else
                        {
                            sum = sum + number1;
                        }

                    }
                    else
                    {
                        int numberValue = number - '0';


                        sum1 = sum1 + numberValue;
                    }
                }
                i++;
            }
        }
        total = sum1 + sum;
        if ((total + control) % 10 != 0)
        {
            await throwBusinessException(PaymentsBusinessMessages.CardNumberInValid);
        }

    }

    public async Task<Payment> PaymentEdit(Payment payment)
    {

        if (payment.CardNumber == null)
        {
            return payment;
        }
        else
        {
            if (payment.SenderAccount == null)
            {
                var realaccount = await _cardRepository.Get1Async(r => r.CardNumber == payment.CardNumber);
                var legalaccount = await _cardRepository.Get1Async(l => l.CardNumber == payment.CardNumber && l.TaxNumber != null);
                if (realaccount != null)
                {
                    payment.SenderAccount = realaccount.IBAN;
                    return payment;
                }
                else if (legalaccount != null)
                {
                    payment.SenderAccount = legalaccount.IBAN;
                    return payment;
                }
                else
                {
                    return payment;
                }
            }
            else
            {
                return payment;
            }

            //var realaccount = await _cardRepository.Get1Async(r => r.CardNumber == payment.CardNumber);
            //var legalaccount = await _cardRepository.Get1Async(l => l.CardNumber == payment.CardNumber && l.TaxNumber != null);
            //if (realaccount != null)
            //{
            //    payment.RecipientAccount = realaccount.IBAN;
            //    return payment;
            //}
            //else if (legalaccount != null)
            //{
            //    payment.RecipientAccount = legalaccount.IBAN;
            //    return payment;
            //}
            //else
            //{
            //    return payment;
            //}
        }
    }
    public async Task PasswordControl(Payment payment)
    {
        if (payment.CardNumber != null)
        {
            var Card = await _cardRepository.GetAsync(c => c.CardNumber == payment.CardNumber);

            if (Card == null || Card.CardPassword != payment.Password)
            {
                await throwBusinessException(PaymentsBusinessMessages.InvalidPassword);
            }
        }




    }
    public async Task LimitControl(Payment payment)
    {
        var Card = await _cardRepository.GetAsync(c => c.CardNumber == payment.CardNumber);
        var CreditCard = await _cardRepository.GetAsync(c=>c.CardNumber ==payment.CardNumber && c.CreditLimit>0);
        if (payment.PaymentTotal > Card.DailyTransactionLimit)
        {
            await throwBusinessException(PaymentsBusinessMessages.DailyLimit);
        }
        if (payment.PaymentTotal>Card.CreditLimit)
        {
            await throwBusinessException(PaymentsBusinessMessages.CreditLimit);
        }
    }
}