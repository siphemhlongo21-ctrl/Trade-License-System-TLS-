namespace C8.TradeLicense.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddItemSubCategoryToBusiness : DbMigration
    {
        public override void Up()
        {
            /*  CreateTable(
                  "dbo.LicenseAmendments",
                  c => new
                      {
                          AmendmentId = c.Int(nullable: false, identity: true),
                          LicenseId = c.Int(nullable: false),
                          ClientId = c.Int(nullable: false),
                          BusinessId = c.Int(nullable: false),
                          AmendmentType = c.String(),
                          StatusId = c.Int(nullable: false),
                          AmendmentDataJson = c.String(),
                          RequestedByUserId = c.Int(nullable: false),
                          RequestedDate = c.DateTime(nullable: false),
                          SubmittedDate = c.DateTime(),
                          ApprovedDate = c.DateTime(),
                          RejectedDate = c.DateTime(),
                          RejectionReason = c.String(),
                      })
                  .PrimaryKey(t => t.AmendmentId)
                  .ForeignKey("dbo.Businesses", t => t.BusinessId)
                  .ForeignKey("dbo.Clients", t => t.ClientId)
                  .ForeignKey("dbo.Licenses", t => t.LicenseId)
                  .ForeignKey("dbo.Status", t => t.StatusId)
                  .Index(t => t.LicenseId)
                  .Index(t => t.ClientId)
                  .Index(t => t.BusinessId)
                  .Index(t => t.StatusId);*/

            AddColumn(
            "dbo.Businesses",
            "ItemSubCategoryId",
            c => c.Int());

            CreateIndex(
                "dbo.Businesses",
                "ItemSubCategoryId");

            AddForeignKey(
                "dbo.Businesses",
                "ItemSubCategoryId",
                "dbo.ItemSubCategories",
                "ItemSubCategoryId");
        }
        
        public override void Down()
        {
            /*  DropForeignKey("dbo.LicenseAmendments", "StatusId", "dbo.Status");
              DropForeignKey("dbo.LicenseAmendments", "LicenseId", "dbo.Licenses");
              DropForeignKey("dbo.LicenseAmendments", "ClientId", "dbo.Clients");
              DropForeignKey("dbo.LicenseAmendments", "BusinessId", "dbo.Businesses");
              DropForeignKey("dbo.Businesses", "ItemSubCategoryId", "dbo.ItemSubCategories");
              DropIndex("dbo.LicenseAmendments", new[] { "StatusId" });
              DropIndex("dbo.LicenseAmendments", new[] { "BusinessId" });
              DropIndex("dbo.LicenseAmendments", new[] { "ClientId" });
              DropIndex("dbo.LicenseAmendments", new[] { "LicenseId" });*/


            DropForeignKey(
           "dbo.Businesses",
           "ItemSubCategoryId",
           "dbo.ItemSubCategories");

            DropIndex(
                "dbo.Businesses",
                new[] { "ItemSubCategoryId" });

            DropColumn(
                "dbo.Businesses",
                "ItemSubCategoryId");

        }
    }
}
