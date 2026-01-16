using Bookstore.Application.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Web.Extensions;

public static class ExceptionHandlingExtensions
{
    public static WebApplication UseBookstoreExceptionHandler(this WebApplication app)
    {
        app.UseExceptionHandler(exceptionApp =>
        {
            exceptionApp.Run(async context =>
            {
                var feature = context.Features.Get<IExceptionHandlerFeature>();
                var exception = feature?.Error;

                if (exception is null)
                {
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    await context.Response.WriteAsJsonAsync(new ProblemDetails
                    {
                        Status = StatusCodes.Status500InternalServerError,
                        Title = "Erro inesperado",
                        Detail = "Exceção não encontrada no pipeline.",
                        Instance = context.Request.Path
                    });
                    return;
                }

                (int status, string title, string detail, IDictionary<string, object?>? extensions) = exception switch
                {
                    NotFoundException nf => (StatusCodes.Status404NotFound, "Não encontrado", nf.Message, null),
                    ConflictException cf => (StatusCodes.Status409Conflict, "Conflito", cf.Message, null),
                    ValidationException ve => (
                        StatusCodes.Status400BadRequest,
                        "Validação falhou",
                        "Um ou mais erros de validação ocorreram.",
                        new Dictionary<string, object?>
                        {
                            ["errors"] = ve.Errors
                                .GroupBy(e => e.PropertyName)
                                .ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage).ToArray())
                        }
                    ),
                    DbUpdateException due => (StatusCodes.Status409Conflict, "Erro de persistência", due.InnerException?.Message ?? due.Message, (IDictionary<string, object?>?)null),
                    _ => (StatusCodes.Status500InternalServerError, "Erro interno", exception.Message, null)
                };

                context.Response.StatusCode = status;
                context.Response.ContentType = "application/problem+json";

                var problem = new ProblemDetails
                {
                    Status = status,
                    Title = title,
                    Detail = detail,
                    Instance = context.Request.Path
                };

                problem.Extensions["traceId"] = context.TraceIdentifier;

                if (extensions is not null)
                {
                    foreach (var kv in extensions)
                    {
                        problem.Extensions[kv.Key] = kv.Value;
                    }
                }

                await context.Response.WriteAsJsonAsync(problem);
            });
        });

        return app;
    }
}
