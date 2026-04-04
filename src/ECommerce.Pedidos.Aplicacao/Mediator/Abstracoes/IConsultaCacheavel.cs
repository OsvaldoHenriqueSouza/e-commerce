namespace ECommerce.Pedidos.Aplicacao.Mediator.Abstracoes;

public interface IConsultaCacheavel
{
    string ChaveCache { get; }
    TimeSpan DuracaoCache { get; }
}
