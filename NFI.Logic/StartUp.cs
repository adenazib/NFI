using System.Reflection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace NFI.Logic
{
    public static class Startup
    {
        public static IServiceCollection AddIdentityApplication(this IServiceCollection services)
        {
            services.AddMediatR(Assembly.GetExecutingAssembly());

            return services;

        }
    }
}
