using System.Linq;
using Microsoft.EntityFrameworkCore;
using MEFOBASE.RfidOwner;

namespace MEFOBASE.EntityFrameworkCore
{
    public class RfidDbContext : DbContext
    {
        public RfidDbContext(DbContextOptions<RfidDbContext> options)
            : base(options)
        {
        }

        // Registering all 13 RFID domain entities as DbSets
        public virtual DbSet<DomainValue> DomainValues { get; set; }
        public virtual DbSet<Organization> Organizations { get; set; }
        public virtual DbSet<Staff> Staffs { get; set; }
        public virtual DbSet<GoodsGroup> GoodsGroups { get; set; }
        public virtual DbSet<Goods> Goods { get; set; }
        public virtual DbSet<ProviderSerialBatch> ProviderSerialBatches { get; set; }
        public virtual DbSet<RfidCard> RfidCards { get; set; }
        public virtual DbSet<CardEtagBinding> CardEtagBindings { get; set; }
        public virtual DbSet<InventoryOrder> InventoryOrders { get; set; }
        public virtual DbSet<InventoryMovement> InventoryMovements { get; set; }
        public virtual DbSet<InventoryMovementSerial> InventoryMovementSerials { get; set; }
        public virtual DbSet<CardLifecycleLog> CardLifecycleLogs { get; set; }
        public virtual DbSet<InventoryBalance> InventoryBalances { get; set; }
        public virtual DbSet<ProviderSerialConfig> ProviderSerialConfigs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Define the primary default schema for this context
            string RFIDOwnerSchema = "rfid_owner";
            modelBuilder.HasDefaultSchema(RFIDOwnerSchema);

            // 2. Map entities to their explicit snake_case database tables.
            modelBuilder.Entity<DomainValue>(b => b.ToTable("domain_value", RFIDOwnerSchema));
            modelBuilder.Entity<Organization>(b => b.ToTable("organization", RFIDOwnerSchema));
            modelBuilder.Entity<Staff>(b => b.ToTable("staff", RFIDOwnerSchema));
            modelBuilder.Entity<GoodsGroup>(b => b.ToTable("goods_group", RFIDOwnerSchema));
            modelBuilder.Entity<Goods>(b => b.ToTable("goods", RFIDOwnerSchema));
            modelBuilder.Entity<ProviderSerialBatch>(b => b.ToTable("provider_serial_batch", RFIDOwnerSchema));
            modelBuilder.Entity<RfidCard>(b => b.ToTable("rfid_card", RFIDOwnerSchema));
            modelBuilder.Entity<CardEtagBinding>(b => b.ToTable("card_etag_binding", RFIDOwnerSchema));
            modelBuilder.Entity<InventoryOrder>(b => b.ToTable("inventory_order", RFIDOwnerSchema));
            modelBuilder.Entity<InventoryMovement>(b => b.ToTable("inventory_movement", RFIDOwnerSchema));
            modelBuilder.Entity<InventoryMovementSerial>(b => b.ToTable("inventory_movement_serial", RFIDOwnerSchema));
            modelBuilder.Entity<CardLifecycleLog>(b => b.ToTable("card_lifecycle_log", RFIDOwnerSchema));
            modelBuilder.Entity<InventoryBalance>(b => b.ToTable("inventory_balance", RFIDOwnerSchema));
            modelBuilder.Entity<ProviderSerialConfig>(b => b.ToTable("provider_serial_config", RFIDOwnerSchema));

            modelBuilder.Entity<ProviderSerialBatch>(entity =>
            {
                entity.ToTable("provider_serial_batch", "rfid_owner");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("batch_id");
                entity.Property(e => e.BatchCode).HasColumnName("batch_code");
                entity.Property(e => e.ProviderOrgId).HasColumnName("provider_org_id");
                entity.Property(e => e.GoodsId).HasColumnName("goods_id");
                entity.Property(e => e.SerialFrom).HasColumnName("serial_from");
                entity.Property(e => e.SerialTo).HasColumnName("serial_to");
                entity.Property(e => e.TotalQuantity).HasColumnName("total_quantity");
                entity.Property(e => e.Status).HasColumnName("status");
                entity.Property(e => e.Note).HasColumnName("note");
                entity.Property(e => e.CreatedBy).HasColumnName("created_by");
                entity.Property(e => e.CancelledBy).HasColumnName("cancelled_by");
                entity.Property(e => e.CancelledAt).HasColumnName("cancelled_at");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            });

            modelBuilder.Entity<InventoryBalance>(entity =>
            {
                entity.ToTable("inventory_balance", "rfid_owner");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("balance_id");
                entity.Property(e => e.OrgId).HasColumnName("org_id");
                entity.Property(e => e.GoodsId).HasColumnName("goods_id");
                entity.Property(e => e.ProviderOrgId).HasColumnName("provider_org_id");
                entity.Property(e => e.GoodsStatus).HasColumnName("goods_status");
                entity.Property(e => e.StockStatus).HasColumnName("stock_status");
                entity.Property(e => e.Quantity).HasColumnName("quantity");
                entity.Property(e => e.AvailableQuantity).HasColumnName("available_quantity");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            });

            modelBuilder.Entity<InventoryMovement>(entity =>
            {
                entity.ToTable("inventory_movement", "rfid_owner");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("movement_id");
                entity.Property(e => e.MovementCode).HasColumnName("movement_code");
                entity.Property(e => e.OrderId).HasColumnName("order_id");
                entity.Property(e => e.MovementType).HasColumnName("movement_type");
                entity.Property(e => e.Status).HasColumnName("status");
                entity.Property(e => e.FromOrgId).HasColumnName("from_org_id");
                entity.Property(e => e.ToOrgId).HasColumnName("to_org_id");
                entity.Property(e => e.ExportStaffId).HasColumnName("export_staff_id");
                entity.Property(e => e.ImportStaffId).HasColumnName("import_staff_id");
                entity.Property(e => e.Note).HasColumnName("note");
                entity.Property(e => e.StartedAt).HasColumnName("started_at");
                entity.Property(e => e.CompletedAt).HasColumnName("completed_at");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            });

            modelBuilder.Entity<InventoryMovementSerial>(entity =>
            {
                entity.ToTable("inventory_movement_serial", "rfid_owner");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("movement_serial_id");
                entity.Property(e => e.MovementId).HasColumnName("movement_id");
                entity.Property(e => e.CardId).HasColumnName("card_id");
                entity.Property(e => e.Serial).HasColumnName("serial");
                entity.Property(e => e.EtagNumber).HasColumnName("etag_number");
                entity.Property(e => e.OldOrgId).HasColumnName("old_org_id");
                entity.Property(e => e.NewOrgId).HasColumnName("new_org_id");
                entity.Property(e => e.OldGoodsStatus).HasColumnName("old_goods_status");
                entity.Property(e => e.NewGoodsStatus).HasColumnName("new_goods_status");
                entity.Property(e => e.OldStockStatus).HasColumnName("old_stock_status");
                entity.Property(e => e.NewStockStatus).HasColumnName("new_stock_status");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            });

            // 3. Global structural convention configuration: convert columns to snake_case and handle standard primary keys
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                var tableName = entity.GetTableName();
                
                foreach (var property in entity.GetProperties())
                {
                    // Convert standard PascalCase names to snake_case column names
                    var storeObjectIdentifier = Microsoft.EntityFrameworkCore.Metadata.StoreObjectIdentifier.Table(tableName, RFIDOwnerSchema);
                    var columnName = property.GetColumnName(storeObjectIdentifier);
                    
                    // Convert column names from property names (e.g. ProviderOrgId -> provider_org_id)
                    var snakeCaseName = string.Concat(property.Name.Select((x, i) => i > 0 && char.IsUpper(x) ? "_" + x.ToString() : x.ToString())).ToLower();
                    
                    // Handle special primary key name overrides for default ABP 'Id' fields
                    if (property.Name == "Id")
                    {
                        if (tableName == "domain_value") property.SetColumnName("domain_id");
                        else if (tableName == "organization") property.SetColumnName("org_id");
                        else if (tableName == "staff") property.SetColumnName("staff_id");
                        else if (tableName == "goods_group") property.SetColumnName("goods_group_id");
                        else if (tableName == "goods") property.SetColumnName("goods_id");
                        else if (tableName == "provider_serial_batch") property.SetColumnName("batch_id");
                        else if (tableName == "rfid_card") property.SetColumnName("card_id");
                        else if (tableName == "card_etag_binding") property.SetColumnName("binding_id");
                        else if (tableName == "inventory_order") property.SetColumnName("order_id");
                        else if (tableName == "inventory_movement") property.SetColumnName("movement_id");
                        else if (tableName == "inventory_movement_serial") property.SetColumnName("movement_serial_id");
                        else if (tableName == "card_lifecycle_log") property.SetColumnName("log_id");
                        else if (tableName == "inventory_balance") property.SetColumnName("balance_id");
                        else if (tableName == "provider_serial_config") property.SetColumnName("id");
                    }
                    else
                    {
                        property.SetColumnName(snakeCaseName);
                    }
                }
            }
        }
    }
}
