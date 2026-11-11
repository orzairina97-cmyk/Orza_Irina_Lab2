using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Orza_Irina_Lab2.Models;

namespace Orza_Irina_Lab2.Pages.AuthorPages;

public class IndexModel : PageModel
{
    private readonly Orza_Irina_Lab2Context _context;

    public IndexModel(Orza_Irina_Lab2Context context)
    {
        _context = context;
    }

    public IList<Author> Author { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Author = await _context.Author.ToListAsync();
    }
}
