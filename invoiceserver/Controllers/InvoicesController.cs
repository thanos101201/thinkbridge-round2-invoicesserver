using Microsoft.AspNetCore.Mvc;
using invoiceserver.Models;
using invoiceserver.Services;

namespace invoiceserver.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _invoiceService;

    public InvoicesController(IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    /// <summary>
    /// Gets a list of all invoices
    /// </summary>
    /// <returns>List of invoices</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Invoice>>> GetInvoices()
    {
        var invoices = await _invoiceService.GetInvoicesAsync();
        return Ok(invoices);
    }
}

