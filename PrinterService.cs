// PrinterService.cs
// Dit bestand beheert de lijst met printers. Hier kun je printers ophalen, toevoegen, enz.
// Voor nu slaan we de printers op in een statische lijst (hard-coded).

using System;
using System.Collections.Generic;
using System.Linq;

namespace PrinterPortal
{
    // PrinterService is een service die de printers beheert.
    // Je kunt hiermee printers ophalen, toevoegen en zoeken.
    public class PrinterService
    {
        // Statische lijst met printers. Dit is hard-coded en wordt elke keer bij het opstarten gevuld.
        // Hier staan de printers die je in het overzicht ziet.
        private static List<Printer> printers = new List<Printer>
        {
            new Printer { Id = 1, Name = "DIGI5", Comment = "First bought printer", PurchaseDate = new DateTime(2018, 6, 15, 13, 45, 30), HoursOperational = 41223.34, HoursSinceLastService = 101.0, NumberOfInkTanks = 10 },
            new Printer { Id = 2, Name = "DIGI7", Comment = "Has a track to continuously carry products through", PurchaseDate = new DateTime(2019, 1, 23, 9, 0, 0), HoursOperational = 18182.988, HoursSinceLastService = 312.3, NumberOfInkTanks = 10 },
            new Printer { Id = 3, Name = "DIGI Compact", Comment = "Is a bit smaller", PurchaseDate = new DateTime(2020, 9, 1, 9, 0, 0), HoursOperational = 11011.12, HoursSinceLastService = 145.1, NumberOfInkTanks = 4 },
            new Printer { Id = 4, Name = "DIGI Compact HC", Comment = "Has multiple track (High Capacity) for higher printing output", PurchaseDate = new DateTime(2021, 8, 8, 11, 0, 0), HoursOperational = 9832.4, HoursSinceLastService = 503.15, NumberOfInkTanks = 5 }
        };

        // Methode om alle printers op te halen
        public List<Printer> GetPrinters()
        {
            return printers;
        }

        // Methode om een printer toe te voegen
        public void AddPrinter(Printer printer)
        {
            // Genereer een nieuw Id (neem het hoogste Id + 1)
            printer.Id = printers.Count > 0 ? printers.Max(p => p.Id) + 1 : 1;
            
            // Zet de aankoopdatum op nu
            printer.PurchaseDate = DateTime.Now;
            
            // Voeg toe aan de lijst
            printers.Add(printer);
        }

        // Methode om een printer op Id te zoeken
        public Printer? GetPrinterById(int id)
        {
            return printers.FirstOrDefault(p => p.Id == id);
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
            }
        }
    }
}
