using System.Reflection;
using Mediator.Abstractions;
using Mediator.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddSimpleMediator(this IServiceCollection services, params Assembly[] assembliesToScan)
        {
            services.AddSingleton<IMediator, Mediator.Core.Mediator>();

            if (assembliesToScan is null || assembliesToScan.Length == 0)
            {
                assembliesToScan = new[] { Assembly.GetCallingAssembly() };
            }

            foreach (var assembly in assembliesToScan.Distinct())
            {
                RegisterHandlers(services, assembly);
            }

            return services;
        }

        private static void RegisterHandlers(IServiceCollection services, Assembly assembly)
        {
            var types = assembly.GetTypes();

            foreach (var type in types)
            {
                if (type.IsAbstract || type.IsInterface)
                {
                    continue;
                }

                foreach (var @interface in type.GetInterfaces())
                {
                    if (@interface.IsGenericType)
                    {
                        var definition = @interface.GetGenericTypeDefinition();

                        if (definition == typeof(IRequestHandler<>))
                        {
                            services.AddTransient(@interface, type);
                        }
                        else if (definition == typeof(IRequestHandler<,>))
                        {
                            services.AddTransient(@interface, type);
                        }
                        else if (definition == typeof(INotificationHandler<>))
                        {
                            services.AddTransient(@interface, type);
                        }
                    }
                }
            }
        }
    }
}

