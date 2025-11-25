using System.Reflection;
using Application.Activities;
using Application.Core;
using Application.Interface;
using Application.PipeLine;
using FluentValidation;
using FluentValidation.AspNetCore;
using Infrastructire.Photos;
using Infrastructire.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Persistence.Interceptor;

namespace API.Extensions {

    public static class ApplicationServices {

        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration cfg) {            
            services.AddDbContext<DataContext>(opt => 
                opt.UseNpgsql(cfg.GetConnectionString("DefaultConnectionString"))
                .AddInterceptors (new QueryInterceptor()));
                
            services.AddCors(options => 
                options.AddPolicy("Cors_Policy", policy => {
                    policy.AllowAnyMethod()
                          .AllowAnyHeader()                          
                          .AllowCredentials() // allow credentials for SignalR requests
                          .WithOrigins("http://localhost:3000");
                })
            );
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(List.Handler).Assembly));          
            // services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingPipelineBehavior<,>));
            services.AddAutoMapper(typeof(MappingProfile).Assembly);
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining<Create>();

            // IHttpContextAccessor service
            services.AddHttpContextAccessor();
            services.AddScoped<IUserAccessor, UserAccessor>();

            services.Configure<CloudinarySettings>(cfg.GetSection("Cloudinary"));
            services.AddScoped<IPhotoAccessor, PhotoAccessor>();

            // add SignalR
            services.AddSignalR();

            return services;
        }
    }
}