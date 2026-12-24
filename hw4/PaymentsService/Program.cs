using Microsoft.EntityFrameworkCore;
using PaymentsService.BackgroundServices;
using PaymentsService.Data;
using PaymentsService.Services;

var builder = WebApplication.CreateBuilder(args);

//API и Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//DB
builder.Services.AddDbContext<PaymentDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<PaymentProcessor>();

//listener
builder.Services.AddHostedService<RabbitListener>();
builder.Services.AddHostedService<PaymentsRabbitSender>();

var app = builder.Build();

//Swagger
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    options.RoutePrefix = string.Empty;
});

//Создание БД
using (var s = app.Services.CreateScope())
{
    s.ServiceProvider.GetRequiredService<PaymentDbContext>().Database.EnsureCreated();
}

app.MapControllers();

app.Run();
