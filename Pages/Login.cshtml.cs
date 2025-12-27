
using dashProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace dashProject.Pages
{
    public class LoginModel : PageModel
    {
        private readonly ILogger<LoginModel> _logger;
        public EFMS db { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public LoginModel(ILogger<LoginModel> logger, EFMS db)
        {
            _logger = logger;
            this.db = db;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Please fill all fields.";
                return Page();
            }

            var userRow = db.ValidateUser(Email, Password);

            if (userRow != null)
            {
                // Login successful
                // Ideally, set session or cookie here
                return RedirectToPage("/Dashboard");
            }

            ErrorMessage = "Invalid credentials.";
            return Page();
        }
    }
}
