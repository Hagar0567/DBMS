using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MimeKit;
using System.Data;
using System.Linq; // for FirstOrDefault
using System.Security.Authentication;

namespace dashProject.Models
{
    public class EmailService
    {
        private readonly EFMS _db;
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(EFMS db, IConfiguration config, ILogger<EmailService> logger)
        {
            _db = db;
            _config = config;
            _logger = logger;
        }

        public async Task FetchAllEmployeeEmailsAsync()
        {
            _logger.LogInformation("Starting email fetch for all employees...");

            // Get all employees with email addresses AND passwords
            DataTable employees = _db.GetEmployeesWithEmail();

            if (employees.Rows.Count == 0)
            {
                _logger.LogWarning("No employees with email addresses and passwords found in database");
                return;
            }

            _logger.LogInformation($"Found {employees.Rows.Count} employees with email sync enabled");

            // Fetch emails for each employee
            foreach (DataRow employee in employees.Rows)
            {
                string employeeEmail = employee["email"].ToString();
                string employeeName = employee["FullName"].ToString();
                string emailPassword = employee["email_password"].ToString();
                string emailProvider = employee["email_provider"]?.ToString() ?? "";

                _logger.LogInformation($"Fetching emails for: {employeeName} ({employeeEmail})");

                try
                {
                    await FetchEmailsForEmployeeAsync(employeeEmail, emailPassword, emailProvider);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error fetching emails for {employeeEmail}: {ex.Message}");
                    // Continue with next employee even if one fails
                }
            }

            _logger.LogInformation("Email fetch completed for all employees");
        }
        private async Task FetchEmailsForEmployeeAsync(string employeeEmail, string password, string provider)
        {
            // Determine IMAP server based on provider or email domain
            string imapServer;
            int imapPort = 993;

            // Use provider if specified, otherwise auto-detect from email domain
            if (!string.IsNullOrWhiteSpace(provider))
            {
                switch (provider.ToLower())
                {
                    case "gmail":
                        imapServer = "imap.gmail.com";
                        break;
                    case "outlook":
                    case "hotmail":
                    case "live":
                        imapServer = "outlook.office365.com";
                        break;
                    case "office365":
                        imapServer = "outlook.office365.com";
                        break;
                    case "yahoo":
                        imapServer = "imap.mail.yahoo.com";
                        break;
                    case "zewailcity":
                    case "custom":
                        // For custom domains, use the provider field as the IMAP server directly
                        imapServer = provider;
                        break;
                    default:
                        // Try to auto-detect
                        imapServer = AutoDetectImapServer(employeeEmail);
                        break;
                }
            }
            else
            {
                // Auto-detect from email domain
                imapServer = AutoDetectImapServer(employeeEmail);
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                _logger.LogWarning($"No password configured for {employeeEmail}. Skipping.");
                return;
            }

            using var client = new ImapClient();

            try
            {
                // ===== FIX: Add SSL certificate validation callback =====
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                // This bypasses SSL certificate validation - use only for testing or trusted internal servers
                // ===== END FIX =====

                // Connect to IMAP server
                _logger.LogInformation($"Attempting to connect to {imapServer}:{imapPort} for {employeeEmail}");
                await client.ConnectAsync(imapServer, imapPort, MailKit.Security.SecureSocketOptions.SslOnConnect);
                _logger.LogInformation($"Connected to {imapServer} for {employeeEmail}");

                // Authenticate
                await client.AuthenticateAsync(employeeEmail, password);
                _logger.LogInformation($"Authenticated as {employeeEmail}");

                // Open inbox
                var inbox = client.Inbox;
                await inbox.OpenAsync(FolderAccess.ReadWrite);

                // Get unread emails from the last 30 days
                var query = SearchQuery.NotSeen
                    .And(SearchQuery.DeliveredAfter(DateTime.Now.AddDays(-30)));

                var uids = await inbox.SearchAsync(query);
                _logger.LogInformation($"Found {uids.Count} unread emails for {employeeEmail}");

                int importedCount = 0;

                foreach (var uid in uids)
                {
                    try
                    {
                        var message = await inbox.GetMessageAsync(uid);

                        // Extract email data
                        string from = message.From.Mailboxes.FirstOrDefault()?.Address ?? "Unknown";
                        string subject = message.Subject ?? "(No Subject)";
                        string messageId = message.MessageId ?? "";

                        // Get email body (prefer plain text, fallback to HTML)
                        string body = "";
                        if (!string.IsNullOrEmpty(message.TextBody))
                        {
                            body = message.TextBody;
                        }
                        else if (!string.IsNullOrEmpty(message.HtmlBody))
                        {
                            // Strip HTML tags for cleaner display
                            body = StripHtmlTags(message.HtmlBody);
                        }

                        // Check if email already exists (avoid duplicates)
                        if (!string.IsNullOrEmpty(messageId) && _db.EmailAlreadyExists(messageId))
                        {
                            _logger.LogInformation($"Email already exists (Message-ID: {messageId}). Skipping.");
                            continue;
                        }

                        // Save to database
                        bool success = _db.AddIncomingEmail(from, subject, body, employeeEmail);

                        if (success)
                        {
                            importedCount++;
                            _logger.LogInformation($"Imported email from {from}: {subject}");

                            // Mark as read in email server (optional - comment out if you want to keep them unread)
                            // await inbox.AddFlagsAsync(uid, MessageFlags.Seen, true);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error processing individual email: {ex.Message}");
                        // Continue with next email
                    }
                }

                _logger.LogInformation($"Imported {importedCount} new emails for {employeeEmail}");

                await client.DisconnectAsync(true);
            }
            catch (AuthenticationException authEx)
            {
                _logger.LogError(authEx, $"Authentication failed for {employeeEmail}. Check password/app password in database.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching emails for {employeeEmail}: {ex.Message}");
            }
        }

        private string AutoDetectImapServer(string email)
        {
            string domain = email.Split('@').LastOrDefault()?.ToLower() ?? "";

            if (domain.Contains("gmail"))
                return "imap.gmail.com";
            else if (domain.Contains("outlook") || domain.Contains("hotmail") || domain.Contains("live"))
                return "outlook.office365.com";
            else if (domain.Contains("yahoo"))
                return "imap.mail.yahoo.com";
            else if (domain.Contains("icloud"))
                return "imap.mail.me.com";
            else if (domain.Contains("aol"))
                return "imap.aol.com";
            else
            {
                // Default to trying common format
                return $"imap.{domain}";
            }
        }
        private string StripHtmlTags(string html)
        {
            if (string.IsNullOrEmpty(html))
                return "";

            // Simple HTML tag removal (for better display)
            return System.Text.RegularExpressions.Regex.Replace(html, "<.*?>", " ")
                .Replace("&nbsp;", " ")
                .Replace("&amp;", "&")
                .Replace("&lt;", "<")
                .Replace("&gt;", ">")
                .Replace("&quot;", "\"")
                .Trim();
        }
    }
}