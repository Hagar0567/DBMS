using Microsoft.AspNetCore.Mvc.RazorPages;
using dashProject.Models;
using System.Data;
using System;

namespace dashProject.Pages
{
	public class DashboardModel : PageModel
	{
		private readonly EFMS DB;

		public DashboardModel(EFMS db)
		{
			DB = db;
		}

		public int TotalClients { get; set; }
		public int TotalEmployees { get; set; }
		public int OpenCases { get; set; }
		public int PendingServices { get; set; }
		public int UnreadEmails { get; set; }
		public int OfficeRequests { get; set; }
		public DataTable RecentActivities { get; set; }

		public void OnGet()
		{
			TotalClients = DB.GetTotalClients();
			TotalEmployees = DB.GetTotalEmployees();
			OpenCases = DB.GetOpenCases();
			PendingServices = DB.GetPendingServices(); // Adjust based on your logic
			UnreadEmails = DB.GetUnreadEmails();
			OfficeRequests = DB.GetOfficeRequestsCount();

			RecentActivities = DB.GetRecentActivities();
		}
	}
}