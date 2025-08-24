using System.Reflection;
using FluentValidation;
using LMS.Application.Behaviors;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace LMS.Application.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddLmsApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());
        return services;
    }
}