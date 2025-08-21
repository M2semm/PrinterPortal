using System.ComponentModel.DataAnnotations;

public class Printer
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; } = string.Empty;
    
    public string Comment { get; set; } = string.Empty;
    
    public DateTime PurchaseDate { get; set; }
    
    [Range(0, double.MaxValue, ErrorMessage = "Hours Operational must be positive")]
    public double HoursOperational { get; set; }
    
    [Range(0, double.MaxValue, ErrorMessage = "Hours Since Last Service must be positive")]
    public double HoursSinceLastService { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Number of Ink Tanks must be at least 1")]
    public int NumberOfInkTanks { get; set; }
}