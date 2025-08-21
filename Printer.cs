// Printer.cs
// Dit bestand beschrijft het Printer-model. Een model is een C#-klasse die de eigenschappen van een printer bevat.
// Elke printer heeft een Id, Naam, Opmerking, Aankoopdatum, aantal uren, etc.

using System;
using System.ComponentModel.DataAnnotations;

namespace PrinterPortal
{
    // Dit is de Printer-klasse. Hiermee kun je een printer-object maken.
    // Een object is een soort "doos" waar je data in stopt.
    public class Printer
    {
        // Uniek nummer voor elke printer
        public int Id { get; set; }

        // Naam van de printer (bijvoorbeeld: DIGI5) - VERPLICHT veld
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        // Opmerking over de printer (optioneel, mag leeg zijn)
        public string Comment { get; set; } = string.Empty;

        // Datum waarop de printer is gekocht
        public DateTime PurchaseDate { get; set; }

        // Totaal aantal uren dat de printer heeft gewerkt - moet positief zijn
        [Range(0, double.MaxValue, ErrorMessage = "Hours Operational must be positive")]
        public double HoursOperational { get; set; }

        // Aantal uren sinds de laatste service - moet positief zijn
        [Range(0, double.MaxValue, ErrorMessage = "Hours Since Last Service must be positive")]
        public double HoursSinceLastService { get; set; }

        // Aantal inkt-tanks in de printer - minimaal 1
        [Range(1, int.MaxValue, ErrorMessage = "Number of Ink Tanks must be at least 1")]
        public int NumberOfInkTanks { get; set; }
    }
}