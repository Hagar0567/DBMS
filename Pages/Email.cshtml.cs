using dashProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace dashProject.Pages
{
    public class EmailModel : PageModel
    {
        private readonly ILogger<EmailModel> _logger;
        private readonly EFMS db;
        private readonly dashProject.Models.EmailService _emailService;


        public EmailModel(ILogger<EmailModel> logger, EFMS db, dashProject.Models.EmailService emailService)
        {
            _logger = logger;
            this.db = db;
            _emailService = emailService;
        }

        public DataTable Emails { get; set; }

        public void OnGet()
        {
            Emails = db.GetEmails();
        }

        public IActionResult OnPostSelectEmail(int Id)
        {
            // Mark email as read
            db.MarkEmailAsRead(Id);

            return RedirectToPage("/Email");
        }

        public IActionResult OnPostConvertToTask(int Id)
        {
            db.MarkEmailAsRead(Id);
            return RedirectToPage("/Tasks", new { Id = Id });
        }

        public IActionResult OnPostAttachToTask(int Id)
        {
            db.MarkEmailAsRead(Id);
            return RedirectToPage("/AttachEmailToTask", new { Id = Id });
        }

        public IActionResult OnPostMarkAsRead(int Id)
        {
            db.MarkEmailAsRead(Id);
            return new JsonResult(new { success = true });
        }

        public IActionResult OnPostMarkAsUnread(int Id)
        {
            db.MarkEmailAsUnread(Id);
            return new JsonResult(new { success = true });
        }

        public async Task<IActionResult> OnPostFetchNow()
        {
            await _emailService.FetchAllEmployeeEmailsAsync();
            return RedirectToPage("/Email");
        }
    }
}
