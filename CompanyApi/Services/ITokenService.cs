namespace CompanyApi.Services
{
    public interface ITokenService
    {
        string GenerateToken(string username, string role);
    }
}
