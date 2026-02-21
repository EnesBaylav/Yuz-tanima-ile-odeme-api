namespace Application.Features.RealPersons.Constants;

public static class RealPersonsOperationClaims
{
    private const string _section = "RealPersons";

    public const string Admin = $"{_section}.Admin";

    public const string Read = $"{_section}.Read";
    public const string Write = $"{_section}.Write";

    public const string Create = $"{_section}.Create";
    public const string Update = $"{_section}.Update";
    public const string Delete = $"{_section}.Delete";
}