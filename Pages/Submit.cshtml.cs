using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AWS_Testing.Models;

namespace AWS_Testing.Pages
{
    public class SubmitModel : PageModel
    {
        [BindProperty]
        public PersonInfo Person { get; set; }

        public bool IsSubmitted { get; set; } = false;

        public void OnGet()
        {
            Person = new PersonInfo();
        }

        public void OnPost()
        {
            if (ModelState.IsValid)
            {
                IsSubmitted = true;
            }
        }
    }
}