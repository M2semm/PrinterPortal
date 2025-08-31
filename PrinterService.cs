// PrinterService.cs
// Dit bestand beheert de lijst met printers. Hier kun je printers ophalen, toevoegen, enz.
// Milestone 3B: Nu gebruiken we Entity Framework Core voor database toegang.

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace PrinterPortal
{
    // PrinterService is een service die de printers beheert.
    // Je kunt hiermee printers ophalen, toevoegen en zoeken.
    // Milestone 3B: Data wordt nu opgeslagen in een database via Entity Framework Core
    public class PrinterService
    {
        // Entity Framework DbContext voor database toegang
        private readonly PrinterDbContext _context;

        // Constructor: Ontvangt de DbContext via Dependency Injection
        public PrinterService(PrinterDbContext context)
        {
            _context = context;
            
            // Zorg ervoor dat de database is aangemaakt en seeded
            _context.Database.EnsureCreated();
        }

        // Methode om alle printers op te halen
        public List<Printer> GetPrinters()
        {
            // Haal alle printers op uit de database
            return _context.Printers.ToList();
        }

        // Methode om een printer toe te voegen
        public void AddPrinter(Printer printer)
        {
            // Bij databases hoef je geen Id handmatig toe te kennen
            // Entity Framework doet dit automatisch (auto-increment)
            
            // Zet de aankoopdatum op nu
            printer.PurchaseDate = DateTime.Now;
            
            // Voeg toe aan de DbContext
            _context.Printers.Add(printer);
            
            // Sla wijzigingen op in de database
            _context.SaveChanges();
        }

        // Methode om een printer op Id te zoeken
        public Printer? GetPrinterById(int id)
        {
            // Zoek in de database naar printer met specifiek Id
            return _context.Printers.FirstOrDefault(p => p.Id == id);
        }

        // Methode om een printer te updaten
        public void UpdatePrinter(Printer updatedPrinter)
        {
            var existingPrinter = GetPrinterById(updatedPrinter.Id);
            if (existingPrinter != null)
            {
                // Update alleen de velden die mogen worden gewijzigd
                existingPrinter.Name = updatedPrinter.Name;
                existingPrinter.Comment = updatedPrinter.Comment;
                existingPrinter.HoursOperational = updatedPrinter.HoursOperational;
                existingPrinter.HoursSinceLastService = updatedPrinter.HoursSinceLastService;
                existingPrinter.NumberOfInkTanks = updatedPrinter.NumberOfInkTanks;
                // PurchaseDate en Id blijven hetzelfde
                
                // Sla wijzigingen op in de database
                _context.SaveChanges();
            }
        }
    }
}
