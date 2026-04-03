using FluentValidation;
using ECommerce.Pedidos.Aplicacao.Mediator.Comportamentos;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Pedidos.Aplicacao.Configuracao;

public static class InjecaoDependenciaAplicacao
{
    public static IServiceCollection AdicionarAplicacao(this IServiceCollection services)
    {
        services.AddMediatR(config =>
            config.RegisterServicesFromAssembly(typeof(InjecaoDependenciaAplicacao).Assembly));

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidacaoComportamento<,>));

        services.AddValidatorsFromAssembly(typeof(InjecaoDependenciaAplicacao).Assembly);

        return services;
    }
}
