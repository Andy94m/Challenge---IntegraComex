namespace Challenge___IntegraComex.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Clientes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cuit = c.String(nullable: false, maxLength: 11),
                        RazonSocial = c.String(maxLength: 200),
                        Telefono = c.String(nullable: false),
                        Direccion = c.String(nullable: false, maxLength: 200),
                        Activo = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Clientes");
        }
    }
}
