using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("books");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Title).HasColumnName("title").IsRequired();
        builder.Property(x => x.PublishedYear).HasColumnName("publishedyear");
        builder.Property(x => x.TotalCopies).HasColumnName("totalcopies");
        builder.Property(x => x.AuthorId).HasColumnName("authorid");
        builder.Property(x => x.IsActive)
            .HasColumnName("isactive")
            .HasDefaultValue(true);

        builder.HasOne(x => x.Author)
            .WithMany(x => x.Books)
            .HasForeignKey(x => x.AuthorId);

        builder.HasMany(x => x.Genres)
            .WithMany(x => x.Books)
            .UsingEntity<Dictionary<string, object>>(
                "bookgenres",
                right => right.HasOne<Genre>()
                    .WithMany()
                    .HasForeignKey("genreid"),
                left => left.HasOne<Book>()
                    .WithMany()
                    .HasForeignKey("bookid"),
                join =>
                {
                    join.ToTable("bookgenres");
                    join.HasKey("bookid", "genreid");
                    join.IndexerProperty<int>("bookid").HasColumnName("bookid");
                    join.IndexerProperty<int>("genreid").HasColumnName("genreid");
                });
    }
}
