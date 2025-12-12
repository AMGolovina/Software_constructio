using Gateway.Clients;
using Gateway.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//HTTP Клиенты
builder.Services.AddHttpClient<IStoringClient, StoringClient>(c => c.BaseAddress = new Uri("http://storing:80"));
builder.Services.AddHttpClient<IAnalysisClient, AnalysisClient>(c => c.BaseAddress = new Uri("http://analysis:80"));

//Сервисы
builder.Services.AddScoped<IGatewayService, GatewayService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();