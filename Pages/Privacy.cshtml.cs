using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages;

public class PrivacyModel(AppDbContext context) : PageModel
{
    public IList<SampleItem> SampleItems { get; private set; } = [];

    public async Task OnGetAsync()
    {
        SampleItems = await context.SampleItems
            .AsNoTracking()
            .OrderBy(i => i.Id)
            .ToListAsync();
    }
}
