using EventApp.Controllers;
using EventApp.Middlewares;
using EventApp.Services;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddSingleton<IEventRepository, InMemoryEventRepository>();
builder.Services.AddSingleton<IEventService, EventService>();
builder.Services.AddSingleton<IBookingRepository, InMemoryBookingRepository>();
builder.Services.AddSingleton<IBookingService, BookingService>();
builder.Services.AddHostedService<BookingBackgroundService>();
builder.Services.AddControllers();
builder.Services.AddOpenApi(options => options.AddOperationTransformer((operation, context, _) =>
{
    if (context.Description.ActionDescriptor is ControllerActionDescriptor
        { ActionName: nameof(EventsController.Create) } action &&
        action.ControllerTypeInfo.AsType() == typeof(EventsController) &&
        operation.Responses?.TryGetValue("201", out var response) == true &&
        response is OpenApiResponse createdResponse)
    {
        createdResponse.Headers ??= new Dictionary<string, IOpenApiHeader>();
        createdResponse.Headers["Location"] = new OpenApiHeader
        {
            Description = "URL of the created event.",
            Required = true,
            Schema = new OpenApiSchema { Type = JsonSchemaType.String, Format = "uri" }
        };
    }

    return Task.CompletedTask;
}));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "EventApp v1");
    });
}

app.UseExceptionHandler();
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();