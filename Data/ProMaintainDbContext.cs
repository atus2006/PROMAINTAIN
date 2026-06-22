using Microsoft.EntityFrameworkCore;
using ProMaintain.Models;

namespace ProMaintain.Data
{
    public class ProMaintainDbContext : DbContext
    {
        public ProMaintainDbContext(DbContextOptions<ProMaintainDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<MaintenanceSchedule> MaintenanceSchedules { get; set; }
        public DbSet<MaintenanceTask> MaintenanceTasks { get; set; }
        public DbSet<ChecklistItem> ChecklistItems { get; set; }
        public DbSet<TaskChecklistResponse> TaskChecklistResponses { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("PROMAINTAIN_USERS", "IUSF");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedNever();
                entity.Property(e => e.Name).IsRequired().HasColumnName("NAME").HasColumnType("varchar2").HasMaxLength(200);
                entity.Property(e => e.Email).IsRequired().HasColumnName("EMAIL").HasColumnType("varchar2").HasMaxLength(200);
                entity.Property(e => e.Password).IsRequired().HasColumnName("PASSWORD").HasColumnType("varchar2").HasMaxLength(500);
                entity.Property(e => e.Role).IsRequired().HasColumnName("ROLE").HasColumnType("varchar2").HasMaxLength(20).HasConversion<string>();
                entity.Property(e => e.Department).HasColumnName("DEPARTMENT").HasColumnType("varchar2").HasMaxLength(200);
                entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT").HasColumnType("date");
            });

            modelBuilder.Entity<Asset>(entity =>
            {
                entity.ToTable("PROMAINTAIN_ASSETS", "IUSF");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedNever();
                entity.Property(e => e.AssetCode).IsRequired().HasColumnName("ASSET_CODE").HasColumnType("varchar2").HasMaxLength(100);
                entity.Property(e => e.Name).IsRequired().HasColumnName("NAME").HasColumnType("varchar2").HasMaxLength(300);
                entity.Property(e => e.Category).IsRequired().HasColumnName("CATEGORY").HasColumnType("varchar2").HasMaxLength(200);
                entity.Property(e => e.SerialNumber).IsRequired().HasColumnName("SERIAL_NUMBER").HasColumnType("varchar2").HasMaxLength(200);
                entity.Property(e => e.IpAddress).HasColumnName("IP_ADDRESS").HasColumnType("varchar2").HasMaxLength(50);
                entity.Property(e => e.Location).IsRequired().HasColumnName("LOCATION").HasColumnType("varchar2").HasMaxLength(300);
                entity.Property(e => e.Department).IsRequired().HasColumnName("DEPARTMENT").HasColumnType("varchar2").HasMaxLength(200);
                entity.Property(e => e.PurchaseDate).HasColumnName("PURCHASE_DATE").HasColumnType("date");
                entity.Property(e => e.WarrantyExpiry).HasColumnName("WARRANTY_EXPIRY").HasColumnType("date");
                entity.Property(e => e.Status).IsRequired().HasColumnName("STATUS").HasColumnType("varchar2").HasMaxLength(30).HasConversion<string>();
                entity.Property(e => e.QrCode).HasColumnName("QR_CODE").HasColumnType("varchar2").HasMaxLength(500);
                entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT").HasColumnType("date");
            });

            modelBuilder.Entity<MaintenanceSchedule>(entity =>
            {
                entity.ToTable("PROMAINTAIN_MAINTENANCE_SCHEDULES", "IUSF");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedNever();
                entity.Property(e => e.AssetId).HasColumnName("ASSET_ID");
                entity.Property(e => e.Title).IsRequired().HasColumnName("TITLE").HasColumnType("varchar2").HasMaxLength(300);
                entity.Property(e => e.MaintenanceType).IsRequired().HasColumnName("MAINTENANCE_TYPE").HasColumnType("varchar2").HasMaxLength(200);
                entity.Property(e => e.Frequency).IsRequired().HasColumnName("FREQUENCY").HasColumnType("varchar2").HasMaxLength(20).HasConversion<string>();
                entity.Property(e => e.IntervalDays).HasColumnName("INTERVAL_DAYS");
                entity.Property(e => e.AssignedTo).HasColumnName("ASSIGNED_TO");
                entity.Property(e => e.Priority).IsRequired().HasColumnName("PRIORITY").HasColumnType("varchar2").HasMaxLength(10).HasConversion<string>();
                entity.Property(e => e.StartDate).HasColumnName("START_DATE").HasColumnType("date");
                entity.Property(e => e.NextDueDate).HasColumnName("NEXT_DUE_DATE").HasColumnType("date");
                entity.Property(e => e.Instructions).HasColumnName("INSTRUCTIONS").HasColumnType("clob");
                entity.Property(e => e.IsActive).HasColumnName("IS_ACTIVE");

                entity.HasOne(e => e.Asset)
                    .WithMany(e => e.MaintenanceSchedules)
                    .HasForeignKey(e => e.AssetId);

                entity.HasOne(e => e.Technician)
                    .WithMany(e => e.AssignedSchedules)
                    .HasForeignKey(e => e.AssignedTo);
            });

            modelBuilder.Entity<MaintenanceTask>(entity =>
            {
                entity.ToTable("PROMAINTAIN_MAINTENANCE_TASKS", "IUSF");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedNever();
                entity.Property(e => e.MaintenanceScheduleId).HasColumnName("MAINTENANCE_SCHEDULE_ID");
                entity.Property(e => e.AssetId).HasColumnName("ASSET_ID");
                entity.Property(e => e.AssignedTo).HasColumnName("ASSIGNED_TO");
                entity.Property(e => e.DueDate).HasColumnName("DUE_DATE").HasColumnType("date");
                entity.Property(e => e.Status).IsRequired().HasColumnName("STATUS").HasColumnType("varchar2").HasMaxLength(20).HasConversion<string>();
                entity.Property(e => e.StartedAt).HasColumnName("STARTED_AT").HasColumnType("date");
                entity.Property(e => e.CompletedAt).HasColumnName("COMPLETED_AT").HasColumnType("date");
                entity.Property(e => e.Remarks).HasColumnName("REMARKS").HasColumnType("clob");
                entity.Property(e => e.UploadedDocumentPath).HasColumnName("UPLOADED_DOCUMENT_PATH").HasColumnType("varchar2").HasMaxLength(1000);
                entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT").HasColumnType("date");

                entity.HasOne(e => e.MaintenanceSchedule)
                    .WithMany(e => e.MaintenanceTasks)
                    .HasForeignKey(e => e.MaintenanceScheduleId);

                entity.HasOne(e => e.Asset)
                    .WithMany(e => e.MaintenanceTasks)
                    .HasForeignKey(e => e.AssetId);

                entity.HasOne(e => e.Technician)
                    .WithMany(e => e.AssignedTasks)
                    .HasForeignKey(e => e.AssignedTo);
            });

            modelBuilder.Entity<ChecklistItem>(entity =>
            {
                entity.ToTable("PROMAINTAIN_CHECKLIST_ITEMS", "IUSF");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedNever();
                entity.Property(e => e.MaintenanceScheduleId).HasColumnName("MAINTENANCE_SCHEDULE_ID");
                entity.Property(e => e.ItemText).IsRequired().HasColumnName("ITEM_TEXT").HasColumnType("varchar2").HasMaxLength(1000);

                entity.HasOne(e => e.MaintenanceSchedule)
                    .WithMany(e => e.ChecklistItems)
                    .HasForeignKey(e => e.MaintenanceScheduleId);
            });

            modelBuilder.Entity<TaskChecklistResponse>(entity =>
            {
                entity.ToTable("PROMAINTAIN_TASK_CHECKLIST_RESPONSES", "IUSF");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedNever();
                entity.Property(e => e.MaintenanceTaskId).HasColumnName("MAINTENANCE_TASK_ID");
                entity.Property(e => e.ChecklistItemId).HasColumnName("CHECKLIST_ITEM_ID");
                entity.Property(e => e.IsChecked).HasColumnName("IS_CHECKED");
                entity.Property(e => e.Comment).HasColumnName("COMMENTS").HasColumnType("varchar2").HasMaxLength(2000);

                entity.HasOne(e => e.MaintenanceTask)
                    .WithMany(e => e.ChecklistResponses)
                    .HasForeignKey(e => e.MaintenanceTaskId);

                entity.HasOne(e => e.ChecklistItem)
                    .WithMany()
                    .HasForeignKey(e => e.ChecklistItemId);
            });

            modelBuilder.Entity<Notification>(entity =>
            {
                entity.ToTable("PROMAINTAIN_NOTIFICATIONS", "IUSF");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedNever();
                entity.Property(e => e.UserId).HasColumnName("USER_ID");
                entity.Property(e => e.Title).IsRequired().HasColumnName("TITLE").HasColumnType("varchar2").HasMaxLength(500);
                entity.Property(e => e.Message).HasColumnName("MESSAGE").HasColumnType("clob");
                entity.Property(e => e.Type).HasColumnName("TYPE").HasColumnType("varchar2").HasMaxLength(100);
                entity.Property(e => e.IsRead).HasColumnName("IS_READ");
                entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT").HasColumnType("date");

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId);
            });
        }
    }
}
