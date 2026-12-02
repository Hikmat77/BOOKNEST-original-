using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.ToTable("authors");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Fullname).HasColumnName("fullname").IsRequired();
        builder.Property(x => x.Country).HasColumnName("country").IsRequired();
        builder.Property(x => x.BirthYear).HasColumnName("birthyear");
        builder.Property(x => x.IsActive)
            .HasColumnName("isactive")
            .HasDefaultValue(true);
    }
}
