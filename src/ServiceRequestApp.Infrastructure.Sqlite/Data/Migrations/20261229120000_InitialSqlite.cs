using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ServiceRequestApp.Domain.Entities;
using ServiceRequestApp.Infrastructure.Data;

#nullable disable

namespace ServiceRequestApp.Infrastructure.Sqlite.Data.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261229120000_InitialSqlite")]
public partial class InitialSqlite : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Pokemons",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                Type = table.Column<string>(type: "TEXT", nullable: false),
                Type2 = table.Column<string>(type: "TEXT", nullable: true),
                SubEvolution = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                Evolution = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                MegaEvolution = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                Region = table.Column<string>(type: "TEXT", nullable: false),
                Generation = table.Column<int>(type: "INTEGER", nullable: false),
                Image = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Pokemons", x => x.Id));
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Pokemons");
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder)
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
