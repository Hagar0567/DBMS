using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;
using dashProject.Models;

namespace dashProject.Pages
{
    public class EmployeesModel : PageModel
    {
        private readonly ILogger<EmployeesModel> _logger;
        public EFMS DB { get; set; }

        public DataTable dt { get; set; }
        public DataTable SearchResult { get; set; }
        public int EmpCount { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SearchSsn { get; set; }

        public EmployeesModel(ILogger<EmployeesModel> logger, EFMS DB)
        {
            _logger = logger;
            this.DB = DB;
        }

        public void OnGet()
        {
            dt = DB.ReadTable("Employee");
            EmpCount = DB.GetEmployeeCount();

            if (!string.IsNullOrWhiteSpace(SearchSsn))
            {
                SearchResult = DB.SearchEmployeeBySSN(SearchSsn.Trim());
            }
        }

        public IActionResult OnPostDelete(string ssn)
        {
            if (string.IsNullOrWhiteSpace(ssn))
            {
                return RedirectToPage();
            }

            try
            {
                DB.DeleteEmployee(ssn);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return RedirectToPage();
        }
    }
}