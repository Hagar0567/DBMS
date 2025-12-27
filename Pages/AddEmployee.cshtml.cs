using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using dashProject.Models;
using System.Data;

namespace dashProject.Pages
{
    public class AddEmployeeModel : PageModel
    {
        private readonly EFMS DB;

        public AddEmployeeModel(EFMS DB)
        {
            this.DB = DB;
        }

        [BindProperty]
        public string Ssn { get; set; }

        [BindProperty]
        public string Fname { get; set; }

        [BindProperty]
        public string Minit { get; set; }

        [BindProperty]
        public string Lname { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string PhoneNumber { get; set; }

        [BindProperty]
        public string Role { get; set; }

        [BindProperty]
        public int? DeptId { get; set; }

        [BindProperty]
        public string SuperSsn { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public DataTable AllEmployees { get; set; }
        public DataTable AllDepartments { get; set; }

        public void OnGet()
        {
            AllEmployees = DB.GetAllEmployeesForDropdown();
            AllDepartments = DB.GetAllDepartmentsForDropdown();
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(Ssn) || string.IsNullOrWhiteSpace(Fname) || string.IsNullOrWhiteSpace(Lname))
            {
                AllEmployees = DB.GetAllEmployeesForDropdown();
                AllDepartments = DB.GetAllDepartmentsForDropdown();
                return Page();
            }

            try
            {
                bool success = DB.AddEmployee(
                    Ssn,
                    Fname,
                    string.IsNullOrWhiteSpace(Minit) ? null : Minit,
                    Lname,
                    string.IsNullOrWhiteSpace(Email) ? null : Email,
                    string.IsNullOrWhiteSpace(PhoneNumber) ? null : PhoneNumber,
                    string.IsNullOrWhiteSpace(Role) ? null : Role,
                    DeptId,
                    string.IsNullOrWhiteSpace(SuperSsn) ? null : SuperSsn,
                    string.IsNullOrWhiteSpace(Password) ? null : Password
                );

                if (success)
                {
                    return RedirectToPage("/Employees");
                }
                else
                {
                    AllEmployees = DB.GetAllEmployeesForDropdown();
                    AllDepartments = DB.GetAllDepartmentsForDropdown();
                    return Page();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                AllEmployees = DB.GetAllEmployeesForDropdown();
                AllDepartments = DB.GetAllDepartmentsForDropdown();
                return Page();
            }
        }
    }
}