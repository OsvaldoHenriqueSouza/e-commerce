using FluentValidation;
using FluentValidation.AspNetCore;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Pedidos.Aplicacao.Configuracao;

public static class InjecaoDependenciaAplicacao
{
    public static IServiceCollection AdicionarAplicacao(this IServiceCollection services)
    {
        services.AddMediatR(config =>
            config.RegisterServicesFromAssembly(typeof(InjecaoDependenciaAplicacao).Assembly));

        services.AddValidatorsFromAssembly(typeof(InjecaoDependenciaAplicacao).Assembly);
        services.AddFluentValidationAutoValidation();

        return services;
    }
}
