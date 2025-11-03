using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
//using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using YourProjectNamespace.Services;
//using System.Collections.Generic;
namespace Andrii.Pages
{
    public class PrivacyModel : PageModel
    {
        private readonly ILogger<PrivacyModel> _logger;
        [BindProperty]
        public string UserName { get; set; }

        [BindProperty]
        public string ReviewText { get; set; }

        public List<(string Name, string Text)> Reviews { get; set; }

        public void OnGet()
        {
            Reviews = ReviewService.GetReviews();
            string dateTime = DateTime.Now.ToString("d", new CultureInfo("en-US"));
            ViewData["TimeStamp"] = dateTime;
        }

        public IActionResult OnPost()
        {
            if (!string.IsNullOrEmpty(UserName) && !string.IsNullOrEmpty(ReviewText))
            {
                ReviewService.SaveReview(UserName, ReviewText);
            }

            return RedirectToPage();
        }
        public PrivacyModel(ILogger<PrivacyModel> logger)
        {
            _logger = logger;
        }

       
    }

}
