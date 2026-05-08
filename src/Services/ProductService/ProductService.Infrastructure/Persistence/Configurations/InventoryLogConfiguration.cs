using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductService.Domain.Entities;

namespace ProductService.Infrastructure.Persistence.Configurations;

public class InventoryLogConfiguration : IEntityTypeConfiguration<InventoryLog>
{
    public void Configure(EntityTypeBuilder<InventoryLog> builder)
    {
        builder.HasKey(l => l.Id);
        builder.Property(l => l.ProductId).IsRequired();
        builder.Property(l => l.QuantityChange).IsRequired();
        builder.Property(l => l.Reason).IsRequired().HasMaxLength(500);
        builder.Property(l => l.CreatedAt).IsRequired();
        builder.HasIndex(l => l.ProductId);
    }
}
