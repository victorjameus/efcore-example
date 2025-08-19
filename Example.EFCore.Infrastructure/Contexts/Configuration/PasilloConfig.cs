using Example.EFCore.Domain.Entities;

namespace Example.EFCore.Infrastructure.Contexts.Configuration
{
    public class PasilloConfig : IEntityTypeConfiguration<Pasillo>
    {
        public void Configure(EntityTypeBuilder<Pasillo> b)
        {
            b.ToTable("Pasillos");
            b.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
            b.HasIndex(x => x.Nombre).IsUnique();
        }
    }
}
