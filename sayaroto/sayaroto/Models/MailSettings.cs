using System;
using System.ComponentModel.DataAnnotations;

namespace sayaroto.Models
{
    /// <summary>
    /// Mail ayarları için model
    /// Web.config'e yazma izni sorununu çözmek için veritabanında saklanır
    /// </summary>
    public class MailSettings
    {
        [Key]
        public int ID { get; set; }

        public string SmtpHost { get; set; }
        public string SmtpPort { get; set; }
        public bool SmtpEnableSsl { get; set; }
        public string SmtpUser { get; set; }
        public string SmtpPassword { get; set; }
        public string SmtpFrom { get; set; }
        public string SmtpTo { get; set; }

        public DateTime addDateTime { get; set; }
        public DateTime? updateDateTime { get; set; }
    }
}

