using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace sayaroto.Models
{
    public class EntityDb : DbContext
    {
        public EntityDb()
        {
            var connectionString = ConfigurationManager.AppSettings["DbConnectionString"];

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("DbConnectionString appSettings anahtari bos veya eksik.");
            }

            Database.Connection.ConnectionString = connectionString;
        }
        public virtual DbSet<Anasayfa> Anasayfas { get; set; }
        public virtual DbSet<Hakkimizda> Hakkimizdas { get; set; }
        public virtual DbSet<İletisim> İletisims { get; set; }
        public virtual DbSet<Urun> Uruns { get; set; }
        public virtual DbSet<Admin> Admins { get; set; }
        public virtual DbSet<Slider> Sliders { get; set; }
        public virtual DbSet<MailSettings> MailSettings { get; set; }
        public virtual DbSet<SiteSettings> SiteSettings { get; set; }
        public virtual DbSet<ContactMessage> ContactMessages { get; set; }
    }
}