using ECommerce.Pedidos.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Pedidos.Infraestrutura.Persistencia.Seed;

public static class PedidosDbContextSeed
{
    public static readonly Guid CompradorSeedId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public static readonly Guid ProdutoSeedAId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid ProdutoSeedBId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public static async Task SeedAsync(Contextos.PedidosDbContext dbContext)
    {
        await SeedCompradorAsync(dbContext);
        await SeedProdutosAsync(dbContext);
    }

    private static async Task SeedCompradorAsync(Contextos.PedidosDbContext dbContext)
    {
        var existe = await dbContext.Compradores.AnyAsync(c => c.Id == CompradorSeedId);
        if (existe)
        {
            return;
        }

        dbContext.Compradores.Add(new Comprador(CompradorSeedId, "Comprador Seed"));
        await dbContext.SaveChangesAsync();
    }

    private static async Task SeedProdutosAsync(Contextos.PedidosDbContext dbContext)
    {
        var produtoAExiste = await dbContext.Produtos.AnyAsync(p => p.Id == ProdutoSeedAId);
        var produtoBExiste = await dbContext.Produtos.AnyAsync(p => p.Id == ProdutoSeedBId);

        if (!produtoAExiste)
        {
            dbContext.Produtos.Add(new Produto(ProdutoSeedAId, "Produto Seed A", 10.00m));
        }

        if (!produtoBExiste)
        {
            dbContext.Produtos.Add(new Produto(ProdutoSeedBId, "Produto Seed B", 25.50m));
        }

        if (!produtoAExiste || !produtoBExiste)
        {
            await dbContext.SaveChangesAsync();
        }
    }
}
