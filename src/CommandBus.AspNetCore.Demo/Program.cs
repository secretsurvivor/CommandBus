using CommandBus.AspNetCore;
using CommandBus.AspNetCore.Demo.Commands;
using CommandBus.AspNetCore.Demo.Infrastructure;
using Scalar.AspNetCore;
using System.CommandLine;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddCommandBus(new RootCommand("A demo project for CommandBus.AspNetCore"), builder => {
    var testCommand = builder.AddCommand<TestCommand>();
    testCommand.AddCommand<HiddenCommand>();
});
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapCommandBus("/commands");

app.Run();
