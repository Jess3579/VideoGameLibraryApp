using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VideoGameLibraryApp.Data;
using VideoGameLibraryApp.Models;

namespace VideoGameLibraryApp.Pages.Genres
{
    public class DetailsModel : PageModel
    {
        private readonly VideoGameLibraryApp.Data.VideoGameLibraryAppContext _context;

        public DetailsModel(VideoGameLibraryApp.Data.VideoGameLibraryAppContext context)
        {
            _context = context;
        }

        public Genre Genre { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var genre = await _context.Genre.FirstOrDefaultAsync(m => m.GenreId == id);

            if (genre is not null)
            {
                Genre = genre;

                return Page();
            }

            return NotFound();
        }
    }
}
