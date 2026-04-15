namespace sayaroto.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMailSettingsTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MailSettings",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        SmtpHost = c.String(),
                        SmtpPort = c.String(maxLength: 10),
                        SmtpEnableSsl = c.Boolean(nullable: false),
                        SmtpUser = c.String(),
                        SmtpPassword = c.String(),
                        SmtpFrom = c.String(),
                        SmtpTo = c.String(),
                        addDateTime = c.DateTime(nullable: false),
                        updateDateTime = c.DateTime(),
                    })
                .PrimaryKey(t => t.ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.MailSettings");
        }
    }
}

