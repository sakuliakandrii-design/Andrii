using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Andrii.Data;
using Andrii.wwwroot.Models;

namespace Andrii.Pages
{
    public class CalendarModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CalendarModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
        }

        // Обробник POST для додавання візиту
        public IActionResult OnPostAddVisit(DateTime VisitDate, int ID_Patient, int? ID_Doctor, string Recommendations)
        {
            var visit = new Visit
            {
                visit_date = VisitDate,
                ID_Patient = ID_Patient,
                ID_Doctor = ID_Doctor,
                recommendations = Recommendations
            };

            _context.Visits.Add(visit);
            _context.SaveChanges();

            return RedirectToPage();
        }
    }
}
