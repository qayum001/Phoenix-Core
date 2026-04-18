using Phoenix.Core.API.Services;
using Phoenix.Core.Application.Extensions;
using Phoenix.Core.MessageBroker.Extensions;
using Phoenix.Core.Persistence.Extensions;
using Phoenix.Core.Scheduler.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();
builder.Services.AddGrpcReflection();

#region Modules
builder.Services.AddApplication();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddMessageBroker();
builder.Services.AddScheduler();
#endregion

var app = builder.Build();

#region gRPC Services 
app.MapGrpcService<UserService>();
app.MapGrpcService<IncidentService>();
app.MapGrpcService<UnitService>();
app.MapGrpcService<TeamService>();
app.MapGrpcService<ShiftService>();
#endregion

if (app.Environment.IsDevelopment())
{
    app.MapGrpcReflectionService();
}

app.Run();

// TODO: передача connection string через переменные окружения
// TODO: перекинуть всю работу с датами на Unix
// TODO: gRPC для дежурств(CRUD)
// TODO: понять нужно ли прокидывать логгер в слой Application через интерфейс
// TODO: стартовые значение для всех Severity 