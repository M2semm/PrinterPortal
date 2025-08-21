public class PrinterService
{
    private List<Printer> _printers;

    public PrinterService()
    {
        // Initialize with the test data from the requirements
        _printers = new List<Printer>
        {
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
        };
    }

    public async Task<List<Printer>> GetAllAsync()
    {
        // We use async to match the pattern from WeatherForecastService
        return await Task.FromResult(_printers);
    }

    public async Task AddPrinterAsync(Printer printer)
    {
        // Generate a new ID
        printer.Id = _printers.Count > 0 ? _printers.Max(p => p.Id) + 1 : 1;
        _printers.Add(printer);
        await Task.CompletedTask;
    }
}