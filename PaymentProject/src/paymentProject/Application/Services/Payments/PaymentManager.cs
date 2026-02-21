using Application.Features.Payments.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;
using Application.Services.RealPersons;
using System.Security.Principal;
using System.Reflection;
using System.IO.Ports;
using System.Text;
using Application.Features.Payments.Commands.Create;
using static Nest.JoinField;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Org.BouncyCastle.Asn1.Ocsp;
using AutoMapper;

namespace Application.Services.Payments;

public class PaymentManager : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly PaymentBusinessRules _paymentBusinessRules;
    private readonly IRealPersonRepository _realPersonRepository;
    private readonly ILegalPersonRepository _legalPersonRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ICardRepository _cardRepository;
    private readonly IDebtRepository _debtRepository;


    public PaymentManager(IPaymentRepository paymentRepository, PaymentBusinessRules paymentBusinessRules, IRealPersonRepository realPersonRepository, ILegalPersonRepository legalPersonRepository, IAccountRepository accountRepository, ICardRepository cardRepository, IDebtRepository debtRepository)

    {
        _paymentRepository = paymentRepository;
        _realPersonRepository = realPersonRepository;
        _legalPersonRepository = legalPersonRepository;
        _paymentBusinessRules = paymentBusinessRules;
        _accountRepository = accountRepository;
        _cardRepository = cardRepository;
        _debtRepository = debtRepository;
    }

    public async Task<Payment?> GetAsync(
        Expression<Func<Payment, bool>> predicate,
        Func<IQueryable<Payment>, IIncludableQueryable<Payment, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        Payment? payment = await _paymentRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return payment;
    }

    public async Task<IPaginate<Payment>?> GetListAsync(
        Expression<Func<Payment, bool>>? predicate = null,
        Func<IQueryable<Payment>, IOrderedQueryable<Payment>>? orderBy = null,
        Func<IQueryable<Payment>, IIncludableQueryable<Payment, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<Payment> paymentList = await _paymentRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return paymentList;
    }

    public async Task<Payment> AddAsync(Payment payment)
    {
        Payment addedPayment = await _paymentRepository.AddAsync(payment);

        return addedPayment;
    }

    public async Task<Payment> UpdateAsync(Payment payment)
    {
        Payment updatedPayment = await _paymentRepository.UpdateAsync(payment);

        return updatedPayment;
    }

    public async Task<Payment> DeleteAsync(Payment payment, bool permanent = false)
    {
        Payment deletedPayment = await _paymentRepository.DeleteAsync(payment);

        return deletedPayment;
    }


    public async Task Paymented(Payment payment)
    {

        Debt? senderDebt = null;
        Account? senderaccount = null;
        //payment = await PaymentEdit(payment);
        //NullControl(payment);
        payment.PaymentTime = DateTime.UtcNow;
        //var senderDebt = await _debtRepository.GetAsync(d => d.CardId ==payment.Id);
        var senderCrediCardDTO = await _cardRepository.Get1Async(a => a.CardType.ToLower() == "kredi kartý" && a.IBAN == payment.SenderAccount);
        if (senderCrediCardDTO !=null)
        {
            var card = await _cardRepository.GetAsync(c => c.CardNumber == senderCrediCardDTO.CardNumber);
            senderaccount = await _accountRepository.GetAsync(a => a.IBAN == senderCrediCardDTO.IBAN);
            if (card != null)
            {
               senderDebt = await _debtRepository.GetAsync(d => d.CardId == card.Id);
            }
        }
        //var card = await _cardRepository.GetAsync(c=>c.CardNumber==senderCrediCardDTO.CardNumber);
        //var senderDebt = await _debtRepository.GetAsync(d => d.CardId == card.Id);
        //var debtDTO = await _debtRepository.Get1Async(d => d.IBAN == senderCrediCardDTO.IBAN);
        //var senderaccount = await _accountRepository.GetAsync(a=>a.IBAN == senderCrediCardDTO.IBAN);

        var senderRealPersonDTO = await _accountRepository.Get1Async(a => a.IBAN == payment.SenderAccount && a.IdentityNumber != null);
        var recipientRealPersonDTO = await _accountRepository.Get1Async(a => a.IBAN == payment.RecipientAccount && a.IdentityNumber != null);
        var senderLegalPersonDTO = await _accountRepository.Get1Async(a => a.IBAN == payment.SenderAccount && a.TaxNumber != null);
        var recipientLegalPersonDTO = await _accountRepository.Get1Async(a => a.IBAN == payment.RecipientAccount && a.TaxNumber != null);
        var senderPerson = await _accountRepository.GetAsync(r => r.IBAN == payment.SenderAccount);
        var recipientPerson = await _accountRepository.GetAsync(r => r.IBAN == payment.RecipientAccount);
        //var senderLegalPerson = await _accountRepository.GetAsync(l => l.IBAN == payment.SenderAccount);
        //var recipientLegalPerson = await _accountRepository.GetAsync(l => l.IBAN == payment.RecipientAccount);


        if (senderCrediCardDTO != null && recipientRealPersonDTO != null)
        {
            payment.Currency = recipientRealPersonDTO.Currency;
            payment.SenderId = (Guid)senderCrediCardDTO.RealAccountId;
            payment.RecipientId = (Guid)recipientRealPersonDTO.RealAccountId;
            senderaccount.AccountAmount = senderaccount.AccountAmount - payment.PaymentTotal;
            recipientPerson.AccountAmount = recipientPerson.AccountAmount + payment.PaymentTotal;
            if (senderDebt != null)
            {
                senderDebt.CreditDebt = senderDebt.CreditDebt + payment.PaymentTotal;
                _debtRepository.Update(senderDebt);
            }
            //senderDebt.CreditDebt = senderDebt.CreditDebt + payment.PaymentTotal;
            //_debtRepository.Update(senderDebt);
            _accountRepository.UpdateAsync(senderaccount);
            _accountRepository.UpdateAsync(recipientPerson);
        }
        else
        {
            // real to real
            if (senderRealPersonDTO != null && recipientRealPersonDTO != null)
            {
                payment.Currency = recipientRealPersonDTO.Currency;
                payment.SenderId = (Guid)senderRealPersonDTO.RealAccountId;
                payment.RecipientId = (Guid)recipientRealPersonDTO.RealAccountId;
                senderPerson.AccountAmount = senderPerson.AccountAmount - payment.PaymentTotal;
                recipientPerson.AccountAmount = recipientPerson.AccountAmount + payment.PaymentTotal;

                _accountRepository.UpdateAsync(senderPerson);
                _accountRepository.UpdateAsync(recipientPerson);
            }
            //real to legal
            else if (senderRealPersonDTO != null && recipientLegalPersonDTO != null)
            {
                payment.Currency = recipientLegalPersonDTO.Currency;
                payment.SenderId = (Guid)senderRealPersonDTO.RealAccountId;
                payment.RecipientId = (Guid)recipientLegalPersonDTO.LegalAccountId;
                senderPerson.AccountAmount = senderPerson.AccountAmount - payment.PaymentTotal;
                recipientPerson.AccountAmount = recipientPerson.AccountAmount + payment.PaymentTotal;
                _accountRepository.UpdateAsync(senderPerson);
                _accountRepository.UpdateAsync(recipientPerson);
            }
            // legal to legal
            else if (senderLegalPersonDTO != null && recipientLegalPersonDTO != null)
            {
                payment.Currency = recipientLegalPersonDTO.Currency;
                payment.SenderId = (Guid)senderLegalPersonDTO.LegalAccountId;
                payment.RecipientId = (Guid)recipientLegalPersonDTO.LegalAccountId;
                senderPerson.AccountAmount = senderPerson.AccountAmount - payment.PaymentTotal;
                recipientPerson.AccountAmount = recipientPerson.AccountAmount + payment.PaymentTotal;
                _accountRepository.UpdateAsync(senderPerson);
                _accountRepository.UpdateAsync(recipientPerson);
            }
            //  legal to real 
            else if (senderLegalPersonDTO != null && recipientRealPersonDTO != null)
            {
                payment.Currency = recipientRealPersonDTO.Currency;
                payment.SenderId = (Guid)senderLegalPersonDTO.LegalAccountId;
                payment.RecipientId = (Guid)recipientRealPersonDTO.RealAccountId;
                senderPerson.AccountAmount = senderPerson.AccountAmount - payment.PaymentTotal;
                recipientPerson.AccountAmount = recipientPerson.AccountAmount + payment.PaymentTotal;
                _accountRepository.UpdateAsync(senderPerson);
                _accountRepository.UpdateAsync(recipientPerson);
            }
        }
    }

    public async Task<Payment> NullControl(Payment payment)
    {
        
        if (payment.CardNumber == null)
        {
            payment.CardNumber = "";
        }
        if (payment.Password == null)
        {
            payment.Password = "";
        }
        return payment;
    }
    public async Task<Payment> PaymentEdit(Payment payment)
    {

        if (payment.CardNumber == null)
        {
            return payment;
        }
        else
        {

            var realaccount = await _cardRepository.Get1Async(r => r.CardNumber == payment.CardNumber && r.IdentityNumber != null);
            var legalaccount = await _cardRepository.Get1Async(l => l.CardNumber == payment.CardNumber && l.TaxNumber != null);
            if (realaccount != null)
            {
                payment.SenderAccount = realaccount.IBAN;
                return payment;
            }
            if (legalaccount != null)
            {
                payment.SenderAccount = legalaccount.IBAN;
                return payment;
            }
            else
            {
                return payment;
            }
        }
    }
    public async Task<Payment>PasswordPort(Payment payment)
    {
        SerialPort _serialPort;

        _serialPort = new SerialPort("COM3", 115200, Parity.None,8, StopBits.One); // COM port ve baud rate'i belirleyin
        _serialPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);
        _serialPort.Open();
        string[] password = new string[4];
        
        for (int i = 0; i < 4; i++)
        {

            password[i] = _serialPort.ReadLine();

        }
        string password2 = password[0] + password[1] + password[2] + password[3];
        payment.Password = password2;
        _serialPort.Close();
        await _paymentBusinessRules.PasswordControl(payment);
        return payment;
        

    }
    private async void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
    {
        SerialPort sp = (SerialPort)sender;
        string indata = sp.ReadExisting();
        
    }

    public async Task<string> PasswordRead()
    {
        SerialPort _serialPort;
        _serialPort = new SerialPort
        {
            PortName = "COM3", // Kullandýðýnýz seri port adý
            BaudRate = 115200, // Baud rate ayarlarý
            Parity = Parity.None,
            DataBits = 8,
            StopBits = StopBits.One,
            Handshake = Handshake.None,
            ReadTimeout = 60000,
            WriteTimeout = 60000,
            NewLine = "\r\n"
        };
        _serialPort.Open();
        try
        {
             // Satýr sonuna kadar veri oku
            string[] password = new string[4];

            for (int i = 0; i < 4; i++)
            {

                password[i] = _serialPort.ReadLine();

            }
            string password2 = password[0] + password[1] + password[2] + password[3];
            //Console.WriteLine("Password received: " + password);
            return password2.Trim(); // Gelen veriyi temizle ve döndür
        }
        catch (TimeoutException)
        {
            //Console.WriteLine("Serial port read timeout.");
            return string.Empty;

        }
        finally
        {
            _serialPort.Close();
        }
    }

    public async Task<CreatePaymentCommand> PaymentEdit1(CreatePaymentCommand command)
    {
        
        if (command.CardNumber == null)
        {
            return command;
        }
        else
        {

            var realaccount = await _cardRepository.Get1Async(r => r.CardNumber == command.CardNumber && r.IdentityNumber != null);
            var legalaccount = await _cardRepository.Get1Async(l => l.CardNumber == command.CardNumber && l.TaxNumber != null);
            if (realaccount != null)
            {
                command.SenderAccount = realaccount.IBAN;
                return command;
            }
            if (legalaccount != null)
            {
                command.SenderAccount = legalaccount.IBAN;
                return command;
            }
            else
            {
                return command;
            }
        }
    }
}
