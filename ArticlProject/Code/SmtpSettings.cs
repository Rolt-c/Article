namespace ArticlProject.Code
{
    /// <summary>Bound from the "Smtp" configuration section. Never commit real values.</summary>
    public class SmtpSettings
    {
        public string Host { get; set; } = "smtp.gmail.com";
        public int Port { get; set; } = 587;
        public string SenderEmail { get; set; } = string.Empty;
        public string SenderName { get; set; } = "مقالاتي";
        /// <summary>A Gmail App Password (requires 2-step verification), not the account password.</summary>
        public string Password { get; set; } = string.Empty;
    }
}
