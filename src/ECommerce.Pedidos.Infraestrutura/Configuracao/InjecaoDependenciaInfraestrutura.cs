using ECommerce.Pedidos.Infraestrutura.Persistencia.Contextos;
using ECommerce.Pedidos.Infraestrutura.Persistencia.Repositorios;
using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Pedidos.Infraestrutura.Configuracao;

public static class InjecaoDependenciaInfraestrutura
{
    public static IServiceCollection AdicionarInfraestrutura(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PedidosDb");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return services;
        }

        services.AddDbContext<PedidosDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IPedidoRepositorio, PedidoRepositorio>();
        services.AddScoped<IConsultaPedidos, ConsultaPedidos>();

        return services;
    }
}
