namespace Application.Features.Payments.Constants;

public static class PaymentsBusinessMessages
{
    public const string SectionName = "Payment";

    public const string PaymentNotExists = "PaymentNotExists";
    public const string RecipientIBANInvalid = "Recipient IBAN is invalid";
    public const string SenderIBANInvalid = "Sender IBAN is invalid";
    public const string SenderAccountNotFunds = "Insufficient Funds!";
    public const string CardNumberInValid = "Card is Invalid";
    public const string InvalidPassword = "Password is Invalid";
    public const string PasswordLenght = "Password not 4 digit";
    public const string NullSenderAccount = "Sender ÝBAN is null";
    public const string NullRecipientAccount = "Recipient ÝBAN is null";
    public const string SameAccount = "Recipient ÝBAN and Sender ÝBAN are the same";
    public const string DailyLimit= "Daily Limit Exceeded";
    public const string CreditLimit = "Insufficient Limit";
}