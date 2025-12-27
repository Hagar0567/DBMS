using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using dashProject.Models;
using System.Data;

namespace dashProject.Pages.Clients
{
	public class IndexModel : PageModel
	{
		private readonly EFMS DB;

		public IndexModel(EFMS db)
		{
			DB = db;
		}

		public string SearchTerm { get; set; }
		public DataTable Clients { get; set; }
		public DataTable SearchResult { get; set; }

		public void OnGet(string searchTerm)
		{
			SearchTerm = searchTerm;
			Clients = DB.GetAllClients();

			if (!string.IsNullOrWhiteSpace(searchTerm))
			{
				SearchResult = DB.SearchClient(searchTerm);
			}
		}

		public IActionResult OnPostDelete(string ssn)
		{
			DB.DeleteClient(ssn);
			return RedirectToPage("/Clients");
		}
	}
}