using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using dashProject.Models;
using System.Data;

namespace dashProject.Pages
{
    public class EditEmployeeModel : PageModel
    {
        private readonly EFMS DB;

        public EditEmployeeModel(EFMS DB)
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

        public DataTable AllEmployees { get; set; }
        public DataTable AllDepartments { get; set; }

        public IActionResult OnGet(string ssn)
        {
            if (string.IsNullOrWhiteSpace(ssn))
            {
                return RedirectToPage("/Employees");
            }

            DataRow employee = DB.GetEmployeeBySSN(ssn);

            if (employee == null)
            {
                return RedirectToPage("/Employees");
            }

            //the data comes as object, so by these little modifications, we can use them as strins or int to display
            Ssn = employee["ssn"].ToString();
            Fname = employee["Fname"].ToString();
            Minit = employee["Minit"].ToString();
            Lname = employee["Lname"].ToString();
            Email = employee["email"].ToString();
            PhoneNumber = employee["phone_number"].ToString();
            Role = employee["role"].ToString();
            DeptId = employee["dept_id"] != DBNull.Value ? Convert.ToInt32(employee["dept_id"]) : null;
            SuperSsn = employee["super_ssn"].ToString();

            AllEmployees = DB.GetAllEmployeesForDropdown();
            AllDepartments = DB.GetAllDepartmentsForDropdown();

            return Page();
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
                bool success = DB.UpdateEmployee(
                    Ssn,
                    Fname,
                    string.IsNullOrWhiteSpace(Minit) ? null : Minit,
                    Lname,
                    string.IsNullOrWhiteSpace(Email) ? null : Email,
                    string.IsNullOrWhiteSpace(PhoneNumber) ? null : PhoneNumber,
                    string.IsNullOrWhiteSpace(Role) ? null : Role,
                    DeptId,
                    string.IsNullOrWhiteSpace(SuperSsn) ? null : SuperSsn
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