using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestorantApi.Modules;

namespace RestorantApi.Data.Configs
{
    public class MenuConfiguration : IEntityTypeConfiguration<Menu>
    {
        public void Configure(EntityTypeBuilder<Menu> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.Description)
                   .HasMaxLength(500);

            builder.Property(x => x.IsActive)
                   .IsRequired();

            // Relation
            builder.HasMany(x => x.Products)
                   .WithOne(p => p.Menu)
                   .HasForeignKey(p => p.MenuId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}