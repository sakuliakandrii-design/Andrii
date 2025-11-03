using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Andrii.Data;
using Andrii.Models;
using Microsoft.AspNetCore.Authorization;

namespace Andrii.Pages
{
   // [Authorize(Roles = "Admin")]
    public class DoctorModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DoctorModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Doctor Doctor { get; set; } = default!;

        public IList<Doctor> DoctorsList { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            DoctorsList = await _context.Doctor.ToListAsync();
            ViewData["ID_Room"] = new SelectList(_context.Set<Room>(), "ID_Room", "room_number");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Doctor.Add(Doctor);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
