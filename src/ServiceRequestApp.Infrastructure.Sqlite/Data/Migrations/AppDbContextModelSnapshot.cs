using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using ServiceRequestApp.Domain.Entities;
using ServiceRequestApp.Infrastructure.Data;

#nullable disable

namespace ServiceRequestApp.Infrastructure.Sqlite.Data.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.3")
            .HasAnnotation("Relational:MaxIdentifierLength", 64);

        modelBuilder.Entity<Pokemon>(entity =>
        {
            entity.Property(p => p.Id).ValueGeneratedOnAdd().HasColumnType("INTEGER");
            entity.Property(p => p.Name).IsRequired().HasMaxLength(30).HasColumnType("TEXT");
            entity.Property(p => p.Type).IsRequired().HasConversion<string>().HasColumnType("TEXT");
            entity.Property(p => p.Type2).HasConversion<string>().HasColumnType("TEXT");
            entity.Property(p => p.SubEvolution).HasMaxLength(30).HasColumnType("TEXT");
            entity.Property(p => p.Evolution).HasMaxLength(30).HasColumnType("TEXT");
            entity.Property(p => p.MegaEvolution).HasMaxLength(30).HasColumnType("TEXT");
            entity.Property(p => p.Region).IsRequired().HasColumnType("TEXT");
            entity.Property(p => p.Generation).HasColumnType("INTEGER");
            entity.Property(p => p.Image).IsRequired().HasColumnType("TEXT");
            entity.HasKey(p => p.Id);
            entity.ToTable("Pokemons");
        });
    }
}
