using ECommerce.Pedidos.Dominio.Entidades;
using ECommerce.Pedidos.Dominio.Enumeracoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Pedidos.Infraestrutura.Persistencia.Mapeamentos;

public sealed class PedidoMapeamento : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("Pedidos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedNever();

        builder.Property(p => p.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(p => p.DataCriacaoUtc)
            .IsRequired();

        builder.HasOne(p => p.Comprador)
            .WithMany()
            .HasForeignKey("CompradorId")
            .IsRequired();

        builder.OwnsMany(p => p.Itens, itens =>
        {
            itens.ToTable("PedidoItens");

            itens.WithOwner().HasForeignKey("PedidoId");

            itens.Property<int>("Id");
            itens.HasKey("Id");

            itens.Property(i => i.ProdutoId)
                .ValueGeneratedNever()
                .IsRequired();

            itens.Property(i => i.NomeProduto)
                .HasMaxLength(200)
                .IsRequired();

            itens.Property(i => i.PrecoUnitario)
                .HasPrecision(18, 2)
                .IsRequired();

            itens.Property(i => i.Quantidade)
                .IsRequired();

            itens.HasIndex("PedidoId");
        });

        builder.Navigation(p => p.Itens)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
