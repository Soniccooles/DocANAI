using Autofac;
using Autofac.Extensions.DependencyInjection;
using DocANAI.Api.Common.Caching;
using DocANAI.Api.Extensions;
using DocANAI.Persistence;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory())
    .ConfigureContainer<ContainerBuilder>(containerBuilder =>
    {
        containerBuilder.RegisterModule(new PersistenceInfrastructureModule
        {
            ConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        });
    });

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(CachingBehavior<,>));
});

builder.Services
    .AddRedisCaching(builder.Configuration)
    .AddClientCors(builder.Configuration)
    .AddSwaggerDocumentation()
    .AddJwtAuthentication(builder.Configuration)
    .AddInfrastructure(builder.Configuration)
    .AddRabbitMqMassTransit(builder.Configuration)
    .AddApiControllers();

var app = builder.Build();

app.UseCors();

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "DocANAI API v1"));

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();