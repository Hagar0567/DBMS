using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using dashProject.Models;
using System.Data;
using System.Text.Json;

namespace dashProject.Pages
{
    public class ReportsModel : PageModel
    {
        [BindProperty(SupportsGet = true)] public DateTime? FilterFrom { get; set; }
        [BindProperty(SupportsGet = true)] public DateTime? FilterTo { get; set; }

        // JSON Data Strings for Frontend
        public string Chart1_TaskStatusJson { get; set; }
        public string Chart2_TasksDeptJson { get; set; }
        public string Chart3_RequestVolumeJson { get; set; }
        public string Chart4_EmailBreakdownJson { get; set; }

        public void OnGet()
        {
            EFMS db = new EFMS();

            // 1. Task Status (Pie)
            var dt1 = db.GetTaskStatusStats(FilterFrom, FilterTo);
            Chart1_TaskStatusJson = ChartToPieJson(dt1, "status", "Count", new[] { "#36A2EB", "#FF6384", "#FFCE56" });

            // 2. Tasks Per Dept (Bar)
            var dt2 = db.GetTasksPerDept(FilterFrom, FilterTo);
            Chart2_TasksDeptJson = ChartToBarJson(dt2, "specialization", "Count", "Tasks");

            // 3. Requests Timeline (Line - Multi Dataset)
            var dt3 = db.GetRequestTimeline(FilterFrom, FilterTo);
            Chart3_RequestVolumeJson = ChartToLineJson(dt3);

            // 4. Email Breakdown (Doughnut - Custom Logic)
            var dt4 = db.GetEmailBreakdown(FilterFrom, FilterTo);
            if (dt4.Rows.Count > 0)
            {
                var row = dt4.Rows[0];
                var data = new[] { Convert.ToInt32(row["Spam"]), Convert.ToInt32(row["Assigned"]), Convert.ToInt32(row["NotRead"]) };
                var labels = new[] { "Spam", "Assigned", "Not Read" };
                var colors = new[] { "#FF6384", "#4BC0C0", "#FFCE56" }; // Red, Green, Yellow

                var chartData = new { labels = labels, datasets = new[] { new { data = data, backgroundColor = colors } } };
                Chart4_EmailBreakdownJson = JsonSerializer.Serialize(chartData);
            }
        }

        // --- JSON HELPERS ---
        private string ChartToPieJson(DataTable dt, string lblCol, string valCol, string[] colors)
        {
            var labels = new List<string>();
            var values = new List<int>();
            foreach (DataRow r in dt.Rows) { labels.Add(r[lblCol].ToString()); values.Add(Convert.ToInt32(r[valCol])); }
            return JsonSerializer.Serialize(new { labels, datasets = new[] { new { data = values, backgroundColor = colors } } });
        }

        private string ChartToBarJson(DataTable dt, string lblCol, string valCol, string label)
        {
            var labels = new List<string>();
            var values = new List<int>();
            foreach (DataRow r in dt.Rows) { labels.Add(r[lblCol].ToString()); values.Add(Convert.ToInt32(r[valCol])); }
            return JsonSerializer.Serialize(new { labels, datasets = new[] { new { label, data = values, backgroundColor = "#36A2EB" } } });
        }

        private string ChartToLineJson(DataTable dt)
        {
            var labels = new List<string>();
            var emails = new List<int>();
            var office = new List<int>();

            foreach (DataRow r in dt.Rows)
            {
                labels.Add(r["DateLabel"].ToString());
                emails.Add(Convert.ToInt32(r["Emails"]));
                office.Add(Convert.ToInt32(r["OfficeRequests"]));
            }

            var datasets = new[]
            {
                new { label = "Emails", data = emails, borderColor = "#36A2EB", tension = 0.3 },
                new { label = "Office Requests", data = office, borderColor = "#FF9F40", tension = 0.3 }
            };

            return JsonSerializer.Serialize(new { labels, datasets });
        }
    }
}