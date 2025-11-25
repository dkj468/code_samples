using System.Text;
using API.Services;
using Domain;
using Infrastructire.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Persistence;

namespace API.Extensions {

    public static class IdentityServices {
        public static IServiceCollection AddIdentityServices(this IServiceCollection Services, IConfiguration config){
            Services.AddIdentityCore<AppUser>(options => {
            options.Password.RequireNonAlphanumeric = false;
            // options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<DataContext>()
            .AddSignInManager<SignInManager<AppUser>>();

            Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options => {
                    options.TokenValidationParameters = new TokenValidationParameters {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["TokenKey"])),
                        ValidateIssuer = false,
                        ValidateAudience = false
                    };

                    // extract the JWT token for SignalR requests
                    options.Events = new JwtBearerEvents {
                        OnMessageReceived = context => {
                            // get the token from query string
                            // NOTE - using WebSocket, token is always passed in query string
                            // NOTE : keyName is fixed

                            var accessToken = context.Request.Query["access_token"];
                            // hook this token to request if this request is for hub
                            var path = context.Request.Path;
                            if(!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/comment")) {
                                context.Token = accessToken;
                            }
                            return Task.CompletedTask;
                        }
                    };
                });

            Services.AddAuthorization(opt => 
                opt.AddPolicy("IsActivityHost" , policy => {
                    policy.Requirements.Add(new HostUserRequirement());
                })
            );

            Services.AddTransient<IAuthorizationHandler, HostUserRequirementHandler>();

            Services.AddScoped<TokenService>();

            return Services;

        }
    }
}