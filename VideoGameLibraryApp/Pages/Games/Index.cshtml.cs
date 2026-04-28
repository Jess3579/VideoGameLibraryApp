using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VideoGameLibraryApp.Data;
using VideoGameLibraryApp.Models;

namespace VideoGameLibraryApp.Pages.Games
{
    public class IndexModel : PageModel
    {
        private readonly VideoGameLibraryApp.Data.VideoGameLibraryAppContext _context;

        public IndexModel(VideoGameLibraryApp.Data.VideoGameLibraryAppContext context)
        {
            _context = context;
        }

        public IList<Game> Game { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Game = await _context.Game
                .Include(g => g.Genre).ToListAsync();
        }
    }
}
