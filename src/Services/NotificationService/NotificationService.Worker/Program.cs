using NotificationService.Infrastructure;
using NotificationService.Application.Features.Notifications.OrderPlaced;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(HandleOrderPlacedCommandHandler).Assembly));

builder.Services.AddInfrastructure(builder.Configuration);

var host = builder.Build();
host.Run();
