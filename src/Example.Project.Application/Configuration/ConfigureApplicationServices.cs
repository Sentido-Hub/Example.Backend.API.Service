using Example.Project.Application.Services;
using Example.Project.Application.Validation;
using Example.Project.Shared.DTOs.Requests;
using Microsoft.Extensions.DependencyInjection;

namespace Example.Project.Application.Configuration
{
    public static class ConfigureApplicationServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            //Services
            services.AddScoped<IPostService, PostService>();
            services.AddScoped<ICommentService, CommentService>();
            services.AddScoped<IImageService, ImageService>();
            
            //Validators
            services.AddTransient<IValidator<CreatePostDto>, CreatePostValidator>();
            services.AddTransient<IValidator<AddCommentDto>, AddCommentValidator>();
            services.AddTransient<IValidator<DeleteCommentDto>, DeleteCommentValidator>();
            services.AddTransient<IValidator<string>, RetrievePostsValidator>();
            services.AddTransient<IAsyncValidator<string>, ImageValidator>();

            return services;
        }
    }
}