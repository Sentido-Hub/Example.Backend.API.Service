using Example.Project.Application.Configuration;
using Example.Project.DeleteComment;
using Example.Project.Infrastructure.Configuration;
using Microsoft.Azure.Functions.Extensions.DependencyInjection;

[assembly: FunctionsStartup(typeof(Startup))]
namespace Example.Project.DeleteComment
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