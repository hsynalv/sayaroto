namespace sayaroto.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddSiteSettingsTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.SiteSettings",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        LogoPath = c.String(),
                        LogoAltText = c.String(),
                        FaviconPath = c.String(),
                        SiteTitle = c.String(),
                        SiteDescription = c.String(),
                        SiteKeywords = c.String(),
                        FooterText = c.String(),
                        CopyrightText = c.String(),
                        FacebookUrl = c.String(),
                        InstagramUrl = c.String(),
                        TwitterUrl = c.String(),
                        LinkedInUrl = c.String(),
                        YouTubeUrl = c.String(),
                        WhatsAppNumber = c.String(),
                        GoogleAnalyticsCode = c.String(),
                        addDateTime = c.DateTime(nullable: false),
                        updateDateTime = c.DateTime(),
                    })
                .PrimaryKey(t => t.ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.SiteSettings");
        }
    }
}




