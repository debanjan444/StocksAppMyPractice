using contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Services;
using StocksAppMyPractice.Models;
namespace StocksAppMyPractice.Controllers
{
    public class TradeController : Controller
    {
        private readonly IFinhubService _finnhubService;
        private readonly IConfiguration _configuration;
        private readonly StockSymbolOptions Stock;
        public TradeController(IFinhubService finnhub, IConfiguration configuration,IOptions<StockSymbolOptions> options)
        {
            _finnhubService = finnhub;
            _configuration = configuration;
            Stock = options.Value;

        }
        [Route("/")]
        public async Task<IActionResult> Index()
        {
            string? symbol = Stock.DefaultStockSymbol;
           Dictionary<string,object>? s =  await _finnhubService.GetQuote(symbol);
            if (s == null)
            {
                return BadRequest("not found s is null in the controller");
            }
            StockDescription stockdes = new StockDescription();
           double v =  Convert.ToDouble(s["c"].ToString());
            stockdes.CurrentPrice = v;
            Dictionary<string, object>? s1 = await _finnhubService.GetProfile(symbol);
            string? nameCompany = s1["name"].ToString();
            string? symbolCompany = s1["ticker"].ToString();
            
            if(nameCompany != null)
            {
                stockdes.CompanyName = nameCompany;
            }
            if (symbolCompany != null) { 
            stockdes.CompanySymbol = symbolCompany;
            }
            ViewBag.apikey = _configuration["apikey"];
            return View(stockdes);
        }
    }
}
