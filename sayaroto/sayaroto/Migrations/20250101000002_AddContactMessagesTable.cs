namespace sayaroto.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddContactMessagesTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ContactMessages",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        LastName = c.String(maxLength: 100),
                        Phone = c.String(maxLength: 20),
                        Email = c.String(nullable: false, maxLength: 255),
                        Message = c.String(nullable: false),
                        IsRead = c.Boolean(nullable: false),
                        ReadDateTime = c.DateTime(),
                        addDateTime = c.DateTime(nullable: false),
                        updateDateTime = c.DateTime(),
                        isDelete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.ContactMessages");
        }
    }
}




