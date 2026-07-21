namespace contracts
{
    public interface IFinhubService
    {
        Task<Dictionary<string, object>?> GetQuote(string s);

        Task<Dictionary<string, object>?> GetProfile(string s);

    }
}
