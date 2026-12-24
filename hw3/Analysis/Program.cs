using Analysis.Services;
using Analysis.Storage;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient("Store", c => { c.Timeout = TimeSpan.FromSeconds(15); c.BaseAddress = new Uri(builder.Configuration["StoringUrl"] ?? "http://storing:80"); });

// Постоянное хранилище отчетов
builder.Services.AddSingleton<WorkStore>();

builder.Services.AddScoped<IPlagiatDetector, PlagiarismAnalyzer>();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
