namespace sayaroto.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<sayaroto.Models.EntityDb>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
        }

        protected override void Seed(sayaroto.Models.EntityDb context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.

            // Örnek iletişim mesajı ekle
            if (!context.ContactMessages.Any())
            {
                context.ContactMessages.Add(new sayaroto.Models.ContactMessage
                {
                    Name = "Ahmet",
                    LastName = "Yılmaz",
                    Phone = "0532 123 45 67",
                    Email = "ahmet.yilmaz@example.com",
                    Message = "Merhaba, engelli otomobil kullanma aparatları hakkında bilgi almak istiyorum. Sol ayak ile gaz ve fren kontrolü için ne tür aparatlarınız var? Fiyat bilgisi de alabilir miyim?",
                    IsRead = false,
                    addDateTime = System.DateTime.Now.AddDays(-2),
                    isDelete = false
                });
                context.SaveChanges();
            }
        }
    }
}
