using contracts;
using Services;
using StocksAppMyPractice;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.Configure<StockSymbolOptions>(builder.Configuration.GetSection("TradingOptions"));
builder.Services.AddScoped<IFinhubService,FinnhubService>();
var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.Run();
