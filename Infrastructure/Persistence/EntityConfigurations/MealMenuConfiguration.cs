using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.EntityConfigurations;

public class MealMenuConfiguration : IEntityTypeConfiguration<MealMenu>
{
    public void Configure(EntityTypeBuilder<MealMenu> builder)
    {
        builder.HasKey(mm => new { mm.MealId, mm.MenuId });

        builder
            .HasOne(mm => mm.Meal)
            .WithMany(m => m.MealMenus)
            .HasForeignKey(mm => mm.MealId);

        builder
            .HasOne(mm => mm.Menu)
            .WithMany(m => m.MealMenus)
            .HasForeignKey(mm => mm.MenuId);

    }
}