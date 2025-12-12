using Analysis.Services;
using Analysis.Storage;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient("Store", c => c.BaseAddress = new Uri("http://storing:80"));

//In-memory хранилище
builder.Services.AddSingleton<InMemoryWorkStore>();

builder.Services.AddScoped<IPlagiatDetector, PlagiarismAnalyzer>();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();