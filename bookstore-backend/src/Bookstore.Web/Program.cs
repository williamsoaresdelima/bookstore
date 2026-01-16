using Bookstore.Application;
using Bookstore.Application.Abstractions;
using Bookstore.Infrastructure;
using Serilog;
using Bookstore.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) => cfg
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext());

builder.Services.AddControllers();

builder.Services.AddBookstoreSwagger();

builder.Services.AddProblemDetails();

builder.Services.AddApplication();

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbInitializer = scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>();
    await dbInitializer.InitializeAsync();
}

app.UseSerilogRequestLogging();

app.UseBookstoreExceptionHandler();

app.UseBookstoreSwagger();

app.MapControllers();

await app.RunAsync();
