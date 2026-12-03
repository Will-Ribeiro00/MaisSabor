using FluentMigrator;

namespace MaisSabor.Infrastructure.Migrations.Versions;

[Tags(MigrationTags.DEVELOPMENT)]
[Migration(DatabaseVersions.SEED_DEVELOPMENT_PRODUCTS, "Insert sample products for development")]
public class Version0000003 : VersionBase
{
    public override void Up()
    {
        string[] proteins = ["Frango assado", "Carne de panela", "Bisteca", "Strogonoff de frango", "Peixe frito", "Linguiça"];
        string[] sideDishes = ["Arroz", "Feijão", "Feijão tropeiro", "Macarrão", "Farofa", "Salada", "Purê de batata"];

        foreach (var name in proteins)
            InsertProduct(name, "Protein", null);

        foreach (var name in sideDishes)
            InsertProduct(name, "SideDish", null);

        InsertProduct("Coca-Cola lata", "Drink", 6.00m);
        InsertProduct("Guaraná lata", "Drink", 5.00m);
        InsertProduct("Suco natural 500 ml", "Drink", 8.00m);
        InsertProduct("Água 500 ml", "Drink", 3.00m);

        InsertProduct("Pudim", "Dessert", 7.00m);
        InsertProduct("Mousse de maracujá", "Dessert", 6.00m);
    }

    private void InsertProduct(string name, string category, decimal? price)
    {
        Insert.IntoTable("product").Row(new
        {
            name,
            category,
            price,
            is_active = true,
            created_at = DateTime.Now
        });
    }
}
