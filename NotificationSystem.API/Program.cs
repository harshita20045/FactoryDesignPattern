using NotificationSystem.Application.Services;
using NotificationSystem.Application.Interfaces;
using NotificationSystem.Domain.Interfaces;
using NotificationSystem.Infrastructure.Notifications;
using NotificationSystem.Infrastructure.Factories;

var builder = WebApplication.CreateBuilder(args);

// Register Services
builder.Services.AddScoped<NotificationService>();

// Register Notifications5
builder.Services.AddScoped<INotification, EmailNotification>();
builder.Services.AddScoped<INotification, SmsNotification>();
builder.Services.AddScoped<INotification, PushNotification>();

// 🔥 IMPORTANT: Register Factory
builder.Services.AddScoped<INotificationFactory, NotificationFactory>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();