using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Net;
using System.Web;
using sayaroto.Models;

namespace sayaroto.Tools
{
    public class Mail
    {
        public string Subject { get; set; }
        public string Message { get; set; }
        public int SmtpPort { get; set; }
        public string To { get; set; }
        public string From { get; set; }
        public string Host { get; set; }
        public string DisplayName { get; set; }
        public string Attachment { get; set; }
        public string CC { get; set; }
        public NetworkCredential Credential { get; set; }
        public bool EnableSsl { get; set; }

        public Mail(string MailSubject, string Recipient, string DisplayName, string MailMessage, string Attachment = null, string cc = null)
        {
            this.Subject = MailSubject;
            this.To = Recipient;
            this.Message = MailMessage;
            this.DisplayName = DisplayName;
            this.Attachment = Attachment;
            this.CC = cc;

            // Önce veritabanından oku, yoksa Web.config'den oku
            string smtpHost = null;
            string smtpPort = null;
            string smtpEnableSsl = null;
            string smtpUser = null;
            string smtpPassword = null;
            string smtpFrom = null;

            try
            {
                // Veritabanından mail ayarlarını oku
                EntityDb db = new EntityDb();
                var mailSettings = db.MailSettings.OrderByDescending(x => x.updateDateTime ?? x.addDateTime).FirstOrDefault();
                
                if (mailSettings != null)
                {
                    smtpHost = mailSettings.SmtpHost;
                    smtpPort = mailSettings.SmtpPort;
                    smtpEnableSsl = mailSettings.SmtpEnableSsl.ToString();
                    smtpUser = mailSettings.SmtpUser;
                    smtpPassword = mailSettings.SmtpPassword;
                    smtpFrom = mailSettings.SmtpFrom;
                }
            }
            catch
            {
                // Veritabanı hatası varsa sessizce devam et, Web.config'den oku
            }

            // Veritabanında yoksa Web.config'den oku
            this.Host = smtpHost ?? ConfigurationManager.AppSettings["SmtpHost"] ?? "smtp.gmail.com";
            this.SmtpPort = int.Parse(smtpPort ?? ConfigurationManager.AppSettings["SmtpPort"] ?? "587");
            this.EnableSsl = bool.Parse(smtpEnableSsl ?? ConfigurationManager.AppSettings["SmtpEnableSsl"] ?? "true");
            
            smtpUser = smtpUser ?? ConfigurationManager.AppSettings["SmtpUser"] ?? "";
            smtpPassword = smtpPassword ?? ConfigurationManager.AppSettings["SmtpPassword"] ?? "";
            this.Credential = new NetworkCredential(smtpUser, smtpPassword);
            
            this.From = smtpFrom ?? ConfigurationManager.AppSettings["SmtpFrom"] ?? smtpUser;
        }

        public static void Send(Mail m)
        {
            try
            {
                MailMessage e_posta = new MailMessage();
                e_posta.From = new MailAddress(m.From, m.DisplayName);
                if (!string.IsNullOrEmpty(m.CC))
                {
                    e_posta.CC.Add(m.CC);
                }
                e_posta.To.Add(m.To);
                e_posta.IsBodyHtml = true;
                e_posta.Subject = m.Subject;
                e_posta.Body = m.Message;
                
                if (!string.IsNullOrEmpty(m.Attachment) && File.Exists(m.Attachment))
                {
                    Attachment attachment = new Attachment(m.Attachment, MediaTypeNames.Application.Octet);
                    ContentDisposition disposition = attachment.ContentDisposition;
                    disposition.CreationDate = File.GetCreationTime(m.Attachment);
                    disposition.ModificationDate = File.GetLastWriteTime(m.Attachment);
                    disposition.ReadDate = File.GetLastAccessTime(m.Attachment);
                    disposition.FileName = Path.GetFileName(m.Attachment);
                    disposition.Size = new FileInfo(m.Attachment).Length;
                    disposition.DispositionType = DispositionTypeNames.Attachment;
                    e_posta.Attachments.Add(attachment);
                }

                SmtpClient smtp = new SmtpClient();
                smtp.Credentials = m.Credential;
                smtp.Host = m.Host;
                smtp.EnableSsl = m.EnableSsl;
                smtp.Port = m.SmtpPort;
                smtp.Send(e_posta);
            }
            catch (Exception ex)
            {
                throw new Exception("Mail gönderilirken hata oluştu: " + ex.Message, ex);
            }
        }
    }
}