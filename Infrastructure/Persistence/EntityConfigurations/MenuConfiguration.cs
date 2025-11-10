using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.EntityConfigurations;

public class MenuConfiguration : IEntityTypeConfiguration<Menu>
{
    public void Configure(EntityTypeBuilder<Menu> builder)
    {
        builder.HasKey(m => m.Id);
        
        builder.Property(m => m.Id).ValueGeneratedOnAdd();
        
        builder.Property(m => m.Title)
            .IsRequired();
        
        builder.Property(m => m.Description)
            .IsRequired(false);
    }
}