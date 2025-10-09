namespace DottiWebAPI.Services
{
    using DottiWebAPI.DTOs;
    using Microsoft.Extensions.Options;
    using System;
    using System.Net;
    using System.Net.Mail;

    public class EmailService
    {
        private string? smtpServer;
        private int smtpPort;
        private string? smtpUser;
        private string? smtpPass;
        private string? autor;
        private string? sender;
        private readonly ParamsEmail _paramsEmail;

        public EmailService(IOptions<ParamsEmail> paramsEmail)
        {
            _paramsEmail = paramsEmail.Value;

            this.smtpServer = _paramsEmail.SmtpServer;
            this.smtpPort = _paramsEmail.SmtpPort;
            this.smtpUser = _paramsEmail.SmtpUser;
            this.smtpPass = _paramsEmail.SmtpPass;
            this.autor = _paramsEmail.Autor;
            this.sender = _paramsEmail.Sender;
        }


        public ResponseDto SendEmail(string from, string to, string subject, string body, string[]? attachmentPaths = null)
        {
            using (MailMessage mail = new MailMessage())
            {
                try
                {
                    mail.From = new MailAddress(sender, autor);
                    mail.To.Add(to);
                    mail.Subject = subject;
                    mail.Body = body;
                    mail.IsBodyHtml = true;

                    if (attachmentPaths != null)
                    {
                        foreach (string attachmentPath in attachmentPaths)
                        {
                            Attachment attachment = new Attachment(attachmentPath);
                            mail.Attachments.Add(attachment);
                        }
                    }
                
                    using (SmtpClient smtp = new SmtpClient(smtpServer, smtpPort))
                    {
                        smtp.Credentials = new NetworkCredential(smtpUser, smtpPass);
                        smtp.EnableSsl = true;
                        smtp.Send(mail);
                    }

                    return new ResponseDto
                    {
                        IsOk = true,
                    };
                }
                catch (Exception ex)
                {
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = ex.Message
                    };
                }
            }
        }
    }
}
