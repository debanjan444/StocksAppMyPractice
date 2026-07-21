using contracts;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Services
{
    public class FinnhubService:IFinhubService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration; 
        public FinnhubService(IHttpClientFactory httpClientFactory,IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration; 
            
        }
        public async Task<Dictionary<string,object>?> GetQuote(string symbol)
        {
            using (HttpClient http = _httpClientFactory.CreateClient())
            {
                HttpRequestMessage req = new HttpRequestMessage()
                {
                    RequestUri = new Uri($"https://finnhub.io/api/v1/quote?symbol={symbol}&token={_configuration["apikey"]}"),
                    Method = HttpMethod.Get
                };
                HttpResponseMessage res = await http.SendAsync(req);
                Stream s = res.Content.ReadAsStream();
                StreamReader reader = new StreamReader(s);
                string line = reader.ReadToEnd(); 

                Dictionary<string,object>? s1 = JsonSerializer.Deserialize<Dictionary<string,object>>(line);
                if(s1 == null)
                {
                    throw new InvalidOperationException("some exception occured");
                }
                if (s1.ContainsKey("error"))
                {
                    throw new InvalidOperationException("some exception occored");
                }
                return s1;
            }
        }

        public async Task<Dictionary<string,object>?> GetProfile(string symbol)
        {
            using (HttpClient http = _httpClientFactory.CreateClient())
            {
                HttpRequestMessage req = new HttpRequestMessage()
                {
                    RequestUri = new Uri($"https://finnhub.io/api/v1/stock/profile2?symbol={symbol}&token=d9ebdi9r01qh241be0sgd9ebdi9r01qh241be0t0"),
                    Method = HttpMethod.Get
                };
                HttpResponseMessage res = await http.SendAsync(req);
                Stream stream = res.Content.ReadAsStream();
                StreamReader reader = new StreamReader(stream);
                string line = reader.ReadToEnd();
                Dictionary<string, object>? dict = JsonSerializer.Deserialize<Dictionary<string, object>>(line);
                if (dict == null)
                {
                    throw new InvalidOperationException("some exception occured in the GetProfile method");
                }
                if (dict.ContainsKey("error") == true)
                {
                    throw new InvalidOperationException("Some Exception occured in the GetProfile method");
                }
                return dict;
            }

        }
    }
}
