using Altura20_Logistics.Extensions;
using Altura20_Logistics.Middlewares;
using Application;
using Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiServices();

builder.Services.AddApplication();

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Use(async (context, next) =>
{
    Console.WriteLine($"METHOD: {context.Request.Method}");
    Console.WriteLine($"PATH: {context.Request.Path}");
    await next();
});


app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseMiddleware<JwtMiddleware>();
app.UseAuthorization();
app.MapControllers();
app.Run();