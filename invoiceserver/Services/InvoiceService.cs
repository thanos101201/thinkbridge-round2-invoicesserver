using System.Text.Json;
using invoiceserver.Models;

namespace invoiceserver.Services;

public class InvoiceService : IInvoiceService
{
    private readonly string _jsonFilePath;
    private readonly ILogger<InvoiceService> _logger;

    public InvoiceService(ILogger<InvoiceService> logger, IWebHostEnvironment environment)
    {
        _logger = logger;
        _jsonFilePath = Path.Combine(environment.ContentRootPath, "Data", "invoices.json");
        
        // Ensure the Data directory exists
        var dataDirectory = Path.GetDirectoryName(_jsonFilePath);
        if (!Directory.Exists(dataDirectory))
        {
            Directory.CreateDirectory(dataDirectory!);
        }

        // Create the file with empty array if it doesn't exist
        if (!File.Exists(_jsonFilePath))
        {
            File.WriteAllText(_jsonFilePath, "[]");
            _logger.LogInformation("Created invoices.json file at {Path}", _jsonFilePath);
        }
    }

    public async Task<IEnumerable<Invoice>> GetInvoicesAsync()
    {
        try
        {
            if (!File.Exists(_jsonFilePath))
            {
                _logger.LogWarning("Invoices file not found at {Path}, returning empty list", _jsonFilePath);
                return new List<Invoice>();
            }

            var jsonContent = await File.ReadAllTextAsync(_jsonFilePath);
            
            if (string.IsNullOrWhiteSpace(jsonContent))
            {
                return new List<Invoice>();
            }

            var invoices = JsonSerializer.Deserialize<List<Invoice>>(jsonContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return invoices ?? new List<Invoice>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading invoices from JSON file");
            throw;
        }
    }
}

