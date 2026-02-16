using Example.Project.Application.Configuration;
using Example.Project.Infrastructure.Configuration;
using Example.Project.RetrievePosts;
using Microsoft.Azure.Functions.Extensions.DependencyInjection;

[assembly: FunctionsStartup(typeof(Startup))]
namespace Example.Project.RetrievePosts
{
    public class Startup : FunctionsStartup
    {
        public override void Configure(IFunctionsHostBuilder builder)
        {
            var configuration = builder.GetContext().Configuration;
            
            builder.Services.AddApplicationServices();
            builder.Services.AddInfrastructureServices(configuration);
        }
    }
}