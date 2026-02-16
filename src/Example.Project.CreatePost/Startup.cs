using Example.Project.Application.Configuration;
using Example.Project.CreatePost;
using Example.Project.Infrastructure.Configuration;
using Microsoft.Azure.Functions.Extensions.DependencyInjection;

[assembly: FunctionsStartup(typeof(Startup))]
namespace Example.Project.CreatePost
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