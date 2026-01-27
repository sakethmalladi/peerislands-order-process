using Microsoft.EntityFrameworkCore;
using OrderProcessing.Application.Services;
using OrderProcessing.Domain.Interfaces;
using OrderProcessing.Infrastructure.BackgroundJobs;
using OrderProcessing.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseInMemoryDatabase("OrderProcessingDb"));

builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddHostedService<OrderProcessingJob>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
