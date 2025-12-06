using invoiceserver.Models;

namespace invoiceserver.Services;

public interface IInvoiceService
{
    Task<IEnumerable<Invoice>> GetInvoicesAsync();
}

