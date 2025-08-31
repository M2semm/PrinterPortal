// PrinterDbContext.cs
// Dit is de Entity Framework DbContext die de database connectie en operaties beheert.
// Milestone 3B: We gebruiken Entity Framework Core voor database toegang.

using Microsoft.EntityFrameworkCore;

namespace PrinterPortal
{
    // DbContext is de main class die Entity Framework gebruikt om met de database te communiceren
    // Het definieert welke tabellen/entities er zijn en hoe ze geconfigureerd zijn
    public class PrinterDbContext : DbContext
    {
        // Constructor die de database opties ontvangt (bijv. In-Memory, SQLite, SQL Server, etc.)
        public PrinterDbContext(DbContextOptions<PrinterDbContext> options) : base(options)
        {
        }

        // DbSet representeert een tabel in de database
        // Elke Printer entity wordt een rij in de Printers tabel
        public DbSet<Printer> Printers { get; set; }

        // OnModelCreating wordt aangeroepen om de database model te configureren
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configureer de Printer entity
            modelBuilder.Entity<Printer>(entity =>
            {
                // Primary key instellen
                entity.HasKey(p => p.Id);
                
                // Id configuratie - auto-increment
                entity.Property(p => p.Id)
                    .ValueGeneratedOnAdd();
                
                // Name is required
                entity.Property(p => p.Name)
                    .IsRequired()
                    .HasMaxLength(100);
                
                // Comment is optional
                entity.Property(p => p.Comment)
                    .HasMaxLength(500);
                
                // DateTime configuratie
                entity.Property(p => p.PurchaseDate)
                    .IsRequired();
                
                // Decimal configuratie voor hours
                entity.Property(p => p.HoursOperational)
                    .HasPrecision(18, 2);
                    
                entity.Property(p => p.HoursSinceLastService)
                    .HasPrecision(18, 2);
                
                // Integer configuratie
                entity.Property(p => p.NumberOfInkTanks)
                    .IsRequired();
            });

            // Seed data - voeg default printers toe aan de database
            SeedData(modelBuilder);
        }

        // Methode om default data toe te voegen aan de database (seeding)
        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Printer>().HasData(
                new Printer 
                { 
                    Id = 1, 
                    Name = "DIGI5", 
                    Comment = "First bought printer", 
                    PurchaseDate = new DateTime(2018, 6, 15, 13, 45, 30), 
                    HoursOperational = 41223.34, 
                    HoursSinceLastService = 101.0, 
                    NumberOfInkTanks = 10 
                },
                new Printer 
                { 
                    Id = 2, 
                    Name = "DIGI7", 
                    Comment = "Has a track to continuously carry products through", 
                    PurchaseDate = new DateTime(2019, 1, 23, 9, 0, 0), 
                    HoursOperational = 18182.988, 
                    HoursSinceLastService = 312.3, 
                    NumberOfInkTanks = 10 
                },
                new Printer 
                { 
                    Id = 3, 
                    Name = "DIGI Compact", 
                    Comment = "Is a bit smaller", 
                    PurchaseDate = new DateTime(2020, 9, 1, 9, 0, 0), 
                    HoursOperational = 11011.12, 
                    HoursSinceLastService = 145.1, 
                    NumberOfInkTanks = 4 
                },
                new Printer 
                { 
                    Id = 4, 
                    Name = "DIGI Compact HC", 
                    Comment = "Has multiple track (High Capacity) for higher printing output", 
                    PurchaseDate = new DateTime(2021, 8, 8, 11, 0, 0), 
                    HoursOperational = 9832.4, 
                    HoursSinceLastService = 503.15, 
                    NumberOfInkTanks = 5 
                }
            );
        }
    }
}
