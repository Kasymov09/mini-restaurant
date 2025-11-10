using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.EntityConfigurations;

public class MealConfiguration : IEntityTypeConfiguration<Meal>
{
    public void Configure(EntityTypeBuilder<Meal> builder)
    {
        builder.HasKey(m => m.Id);
        
        builder.Property(m => m.Id).ValueGeneratedOnAdd();
        
        builder.Property(m => m.Name)
            .HasMaxLength(100)
            .IsRequired();
        
        builder.Property(m => m.Description)
            .HasMaxLength(500)
            .IsRequired();
        
        builder.Property(m => m.Price)
            .IsRequired();
        
        
    }
}