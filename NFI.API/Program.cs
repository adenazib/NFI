using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NFI.API._;
using NFI.Logic;
using Elmah.Io.AspNetCore;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

builder.Services.AddControllers(
    options =>
    {
        options.Filters.Add<ExceptionFilter>();
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    });
//builder.Services.AddElmahIo(options =>
//{
//    options.ApiKey = "afd6d93332b041d3aa448ca3d7adb613";
//    options.LogId = new Guid("7efc2daa-e7ff-4df8-88ab-614baa4c5e53");
//});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddValidatorsFromAssembly(typeof(Startup).Assembly);
services.AddIdentityApplication();

SentrySdk.Init(options =>
{
    options.Dsn = "https://fc11f3f8e4ecf2cde94122b8b9ce147c@o4510469985665024.ingest.us.sentry.io/4510469987827712";
    options.Debug = true;
    // Adds request URL and headers, IP and name for users, etc.
    options.SendDefaultPii = true;
    options.AttachStacktrace = true;
    options.TracesSampleRate = 1;
});


IWebHostEnvironment env = builder.Environment;
var app = builder.Build();
//app.UseElmahIo();

ExceptionFilter.Configure(env, app.Services.GetRequiredService<IHttpContextAccessor>());
//app.UseMiddleware<ExceptionFilter>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
