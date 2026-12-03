using FluentMigrator;
using MaisSabor.Domain.ValueObjects;
using System.Data;

namespace MaisSabor.Infrastructure.Migrations.Versions;

public class Version0000001
{
    [Migration(DatabaseVersions.INITIAL_TABLES, "Create the initial tables")]
    public class Version0000001 : VersionBase
    {
        public override void Up()
        {
            CreateTable("product")
                .WithColumn("name").AsString(MaisSaborRuleConstants.PRODUCT_NAME_MAX_LENGTH).NotNullable()
                .WithColumn("category").AsString(20).NotNullable()
                .WithColumn("price").AsDecimal(10, 2).Nullable()
                .WithColumn("is_active").AsBoolean().NotNullable();

            CreateTable("settings")
                .WithColumn("small_meal_price").AsDecimal(10, 2).NotNullable()
                .WithColumn("medium_meal_price").AsDecimal(10, 2).NotNullable()
                .WithColumn("extra_protein_price").AsDecimal(10, 2).NotNullable()
                .WithColumn("backup_folder").AsString(MaisSaborRuleConstants.BACKUP_FOLDER_MAX_LENGTH).NotNullable()
                .WithColumn("backup_copies_to_keep").AsInt32().NotNullable()
                .WithColumn("updated_at").AsDateTime().Nullable();

            CreateTable("work_day")
                .WithColumn("date").AsDate().NotNullable().Unique()
                .WithColumn("closed_at").AsDateTime().Nullable()
                .WithColumn("closed_automatically").AsBoolean().NotNullable();

            CreateTable("work_day_menu_item")
                .WithColumn("work_day_id").AsInt32().NotNullable()
                    .ForeignKey("fk_work_day_menu_item_work_day", "work_day", "id").OnDelete(Rule.Cascade)
                .WithColumn("product_id").AsInt32().NotNullable()
                    .ForeignKey("fk_work_day_menu_item_product", "product", "id");

            Create.Index("ux_work_day_menu_item_day_product").OnTable("work_day_menu_item")
               .OnColumn("work_day_id").Ascending()
               .OnColumn("product_id").Ascending()
               .WithOptions().Unique();

            CreateTable("customer_order")
                .WithColumn("work_day_id").AsInt32().NotNullable()
                    .ForeignKey("fk_customer_order_work_day", "work_day", "id")
                .WithColumn("number").AsInt32().NotNullable()
                .WithColumn("customer_name").AsString(MaisSaborRuleConstants.CUSTOMER_NAME_MAX_LENGTH).NotNullable()
                .WithColumn("phone").AsString(MaisSaborRuleConstants.PHONE_MAX_LENGTH).Nullable()
                .WithColumn("address").AsString(MaisSaborRuleConstants.ADDRESS_MAX_LENGTH).Nullable()
                .WithColumn("note").AsString(MaisSaborRuleConstants.NOTE_MAX_LENGTH).Nullable()
                .WithColumn("payment_method").AsString(10).NotNullable()
                .WithColumn("delivery_fee").AsDecimal(10, 2).Nullable()
                .WithColumn("updated_at").AsDateTime().Nullable();

            Create.Index("ux_customer_order_day_number").OnTable("customer_order")
                .OnColumn("work_day_id").Ascending()
                .OnColumn("number").Ascending()
                .WithOptions().Unique();

            CreateTable("order_meal")
                .WithColumn("order_id").AsInt32().NotNullable()
                    .ForeignKey("fk_order_meal_customer_order", "customer_order", "id").OnDelete(Rule.Cascade)
                .WithColumn("size").AsString(10).NotNullable()
                .WithColumn("quantity").AsInt32().NotNullable()
                .WithColumn("base_price").AsDecimal(10, 2).NotNullable()
                .WithColumn("extra_protein_price").AsDecimal(10, 2).NotNullable();

            CreateTable("order_meal_component")
                .WithColumn("order_meal_id").AsInt32().NotNullable()
                    .ForeignKey("fk_order_meal_component_order_meal", "order_meal", "id").OnDelete(Rule.Cascade)
                .WithColumn("product_id").AsInt32().NotNullable()
                    .ForeignKey("fk_order_meal_component_product", "product", "id")
                .WithColumn("product_name").AsString(MaisSaborRuleConstants.PRODUCT_NAME_MAX_LENGTH).NotNullable()
                .WithColumn("category").AsString(20).NotNullable();

            CreateTable("order_item")
                .WithColumn("order_id").AsInt32().NotNullable()
                    .ForeignKey("fk_order_item_customer_order", "customer_order", "id").OnDelete(Rule.Cascade)
                .WithColumn("product_id").AsInt32().NotNullable()
                    .ForeignKey("fk_order_item_product", "product", "id")
                .WithColumn("product_name").AsString(MaisSaborRuleConstants.PRODUCT_NAME_MAX_LENGTH).NotNullable()
                .WithColumn("unit_price").AsDecimal(10, 2).NotNullable()
                .WithColumn("quantity").AsInt32().NotNullable();
        }
    }
}
