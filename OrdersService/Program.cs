using Microsoft.EntityFrameworkCore;
using OrdersService.BackgroundServices;
using OrdersService.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<OrderDbContext>(opt => 
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHostedService<RabbitSender>();
builder.Services.AddHostedService<PaymentStatusListener>();

var app = builder.Build();

//Swagger 
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    options.RoutePrefix = string.Empty; 
});

using (var s = app.Services.CreateScope())
{
    s.ServiceProvider.GetRequiredService<OrderDbContext>().Database.EnsureCreated();
}

app.MapControllers();
app.Run();