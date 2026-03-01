// See https://aka.ms/new-console-template for more information
using Infrastructure;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Application;
using Presentation;

var builder = Host.CreateDefaultBuilder(args);
var host = builder.ConfigureServices(services =>
{
    services.AddInfrastructure();
    services.AddApplication();
    services.AddPresentation();
}).Build();

var workflow = host.Services.GetRequiredService<Presentation.Commands.CreateSaleWorkflow>();
workflow.Run();

var showCommand = host.Services.GetRequiredService<Presentation.Commands.ShowSalesCommand>();
showCommand.Execute();

