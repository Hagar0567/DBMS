using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using dashProject.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Data;

namespace dashProject.Pages
{
	public class OfficeRequestsModel : PageModel
	{
		private readonly EFMS DB;

		public OfficeRequestsModel(EFMS db)
		{
			DB = db;
		}

		[BindProperty]
		public string ClientId { get; set; }  // SSN from Client table

		[BindProperty]
		public string RequestTitle { get; set; }

		[BindProperty]
		public string RequestBody { get; set; }

		[BindProperty]
		public List<IFormFile> Attachments { get; set; } = new();

		public DataTable Clients { get; set; }

		public void OnGet()
		{
			Clients = DB.GetAllClients();
		}

		public async Task<IActionResult> OnPostAsync()
		{
			if (!ModelState.IsValid)
			{
				Clients = DB.GetAllClients(); // Reload clients if validation fails
				return Page();
			}

			try
			{
				// Save to database
				bool success = DB.AddOfficeRequest(ClientId, RequestTitle, RequestBody);

				if (success)
				{
					// Save attachments (if any)
					foreach (var file in Attachments)
					{
						if (file != null && file.Length > 0)
						{
							var fileName = Path.GetFileName(file.FileName);
							var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", fileName);
							using (var stream = new FileStream(filePath, FileMode.Create))
							{
								await file.CopyToAsync(stream);
							}
						}
					}

					// Set success message ONLY if save succeeded
					TempData["Success"] = "Request submitted successfully!";
					return RedirectToPage();
				}
				else
				{
					// If save failed
					TempData["Error"] = "Failed to submit request. Please try again.";
					Clients = DB.GetAllClients();
					return Page();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				TempData["Error"] = "An error occurred: " + ex.Message;
				Clients = DB.GetAllClients();
				return Page();
			}
		}
	}
}