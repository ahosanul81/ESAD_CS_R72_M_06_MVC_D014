namespace ESAD_CS_R72_M_06_MVC_D014.Migrations.Sports
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ScriptSports : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Players",
                c => new
                    {
                        PlayerId = c.Int(nullable: false, identity: true),
                        PlayerName = c.String(nullable: false, maxLength: 50),
                        date = c.DateTime(nullable: false),
                        Grade = c.Int(),
                        PicturePath = c.String(),
                        SportsId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.PlayerId)
                .ForeignKey("dbo.Sports", t => t.SportsId, cascadeDelete: true)
                .Index(t => t.SportsId);
            
            CreateTable(
                "dbo.Sports",
                c => new
                    {
                        SportsId = c.Int(nullable: false, identity: true),
                        SportsName = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.SportsId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Players", "SportsId", "dbo.Sports");
            DropIndex("dbo.Players", new[] { "SportsId" });
            DropTable("dbo.Sports");
            DropTable("dbo.Players");
        }
    }
}
