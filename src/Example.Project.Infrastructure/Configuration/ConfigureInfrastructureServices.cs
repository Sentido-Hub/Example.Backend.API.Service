using Azure.Storage.Blobs;
using Example.Project.Core.Data;
using Example.Project.Infrastructure.Repositories;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Example.Project.Infrastructure.Configuration
{
    public static class ConfigureInfrastructureServices
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            var cosmosDbConnectionString = configuration["CosmosDb:ConnectionString"];
            var cosmosDbDatabaseName = configuration["CosmosDb:DatabaseName"];
            var cosmosDbPostContainerName = configuration["CosmosDb:PostContainerName"];
            var cosmosDbCommentContainerName = configuration["CosmosDb:CommentContainerName"];
            
            var blobStorageConnectionString = configuration["blobStorage:ConnectionString"];
            var rawImageContainerName = configuration["blobStorage:RawImageContainerName"];
            var processedImageContainerName = configuration["blobStorage:ProcessedImageContainerName"];
            
            // Cosmos DB setup
            if (!string.IsNullOrWhiteSpace(cosmosDbConnectionString))
            {
                var cosmosClient = new CosmosClient(cosmosDbConnectionString);
                
                services.AddSingleton(cosmosClient);
                
                services.AddScoped<IPostRepository>(sp =>
                {
                    var logger = sp.GetRequiredService<ILogger<CosmosDbPostRepository>>();
                    return new CosmosDbPostRepository(
                        cosmosClient,
                        cosmosDbDatabaseName,
                        cosmosDbPostContainerName,
                        logger);
                });

                services.AddScoped<ICommentRepository>(sp =>
                {
                    var logger = sp.GetRequiredService<ILogger<CosmosDbCommentRepository>>();
                    return new CosmosDbCommentRepository(
                        cosmosClient,
                        cosmosDbDatabaseName,
                        cosmosDbCommentContainerName,
                        logger);
                });
            }
            
            // Blob Storage setup
            if (!string.IsNullOrWhiteSpace(blobStorageConnectionString))
            {
                var blobServiceClient = new BlobServiceClient(blobStorageConnectionString);
                var rawImageContainerClient = blobServiceClient.GetBlobContainerClient(rawImageContainerName);
                var processedImageContainerClient = blobServiceClient.GetBlobContainerClient(processedImageContainerName);
                
                services.AddSingleton(rawImageContainerClient);
                services.AddSingleton(processedImageContainerClient);
                
                services.AddScoped<IImageRepository>(sp =>
                {
                    var logger = sp.GetRequiredService<ILogger<BlobStorageImageRepository>>();
                    return new BlobStorageImageRepository(
                        rawImageContainerClient,
                        processedImageContainerClient,
                        logger);
                });
            }

            return services;
        }
    }
}