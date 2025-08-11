
using CoreWCF.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

WebApplicationBuilder builder = WebApplication.CreateBuilder(new WebApplicationOptions()
{
    EnvironmentName = Environments.Development,
});

builder.Services.AddServiceModelServices();
builder.Build();