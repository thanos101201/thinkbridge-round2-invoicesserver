namespace invoiceserver.Models;

public class Invoice
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Price { get; set; }
}

