using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace ProMaintain.Models
{
    public partial class ModelContext : DbContext
    {
        public ModelContext()                
        {
        }

        public ModelContext(DbContextOptions<ModelContext> options)
            : base(options)
        {
        }

        public virtual DbSet<PromaintainAssets> PromaintainAssets { get; set; }
        public virtual DbSet<PromaintainChecklistItems> PromaintainChecklistItems { get; set; }
        public virtual DbSet<PromaintainMaintenanceSchedules> PromaintainMaintenanceSchedules { get; set; }
        public virtual DbSet<PromaintainMaintenanceTasks> PromaintainMaintenanceTasks { get; set; }
        public virtual DbSet<PromaintainNotifications> PromaintainNotifications { get; set; }
        public virtual DbSet<PromaintainTaskChecklistResponses> PromaintainTaskChecklistResponses { get; set; }
        public virtual DbSet<PromaintainUsers> PromaintainUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PromaintainAssets>(entity =>
            {
                entity.ToTable("PROMAINTAIN_ASSETS", "IUSF");

                entity.HasIndex(e => e.AssetCode)
                    .HasName("UQ_PROMAINTAIN_ASSETS_CODE")
                    .IsUnique();

                entity.HasIndex(e => e.Id)
                    .HasName("PK_PROMAINTAIN_ASSETS")
                    .IsUnique();

                entity.HasIndex(e => e.SerialNumber)
                    .HasName("UQ_PROMAINTAIN_ASSETS_SERIAL")
                    .IsUnique();

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.AssetCode)
                    .IsRequired()
                    .HasColumnName("ASSET_CODE")
                    .HasColumnType("varchar2")
                    .HasMaxLength(100);

                entity.Property(e => e.Category)
                    .IsRequired()
                    .HasColumnName("CATEGORY")
                    .HasColumnType("varchar2")
                    .HasMaxLength(200);

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("CREATED_AT")
                    .HasColumnType("date");

                entity.Property(e => e.Department)
                    .IsRequired()
                    .HasColumnName("DEPARTMENT")
                    .HasColumnType("varchar2")
                    .HasMaxLength(200);

                entity.Property(e => e.IpAddress)
                    .HasColumnName("IP_ADDRESS")
                    .HasColumnType("varchar2")
                    .HasMaxLength(50);

                entity.Property(e => e.Location)
                    .IsRequired()
                    .HasColumnName("LOCATION")
                    .HasColumnType("varchar2")
                    .HasMaxLength(300);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasColumnType("varchar2")
                    .HasMaxLength(300);

                entity.Property(e => e.PurchaseDate)
                    .HasColumnName("PURCHASE_DATE")
                    .HasColumnType("date");

                entity.Property(e => e.QrCode)
                    .HasColumnName("QR_CODE")
                    .HasColumnType("varchar2")
                    .HasMaxLength(500);

                entity.Property(e => e.SerialNumber)
                    .IsRequired()
                    .HasColumnName("SERIAL_NUMBER")
                    .HasColumnType("varchar2")
                    .HasMaxLength(200);

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasColumnName("STATUS")
                    .HasColumnType("varchar2")
                    .HasMaxLength(30);

                entity.Property(e => e.WarrantyExpiry)
                    .HasColumnName("WARRANTY_EXPIRY")
                    .HasColumnType("date");
            });

            modelBuilder.Entity<PromaintainChecklistItems>(entity =>
            {
                entity.ToTable("PROMAINTAIN_CHECKLIST_ITEMS", "IUSF");

                entity.HasIndex(e => e.Id)
                    .HasName("PK_PROMAINTAIN_CHECKLIST_ITEMS")
                    .IsUnique();

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ItemText)
                    .IsRequired()
                    .HasColumnName("ITEM_TEXT")
                    .HasColumnType("varchar2")
                    .HasMaxLength(1000);

                entity.Property(e => e.MaintenanceScheduleId).HasColumnName("MAINTENANCE_SCHEDULE_ID");
            });

            modelBuilder.Entity<PromaintainMaintenanceSchedules>(entity =>
            {
                entity.ToTable("PROMAINTAIN_MAINTENANCE_SCHEDULES", "IUSF");

                entity.HasIndex(e => e.Id)
                    .HasName("PK_PROMAINTAIN_MAINT_SCHED")
                    .IsUnique();

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.AssetId).HasColumnName("ASSET_ID");

                entity.Property(e => e.AssignedTo).HasColumnName("ASSIGNED_TO");

                entity.Property(e => e.Frequency)
                    .IsRequired()
                    .HasColumnName("FREQUENCY")
                    .HasColumnType("varchar2")
                    .HasMaxLength(20);

                entity.Property(e => e.Instructions)
                    .HasColumnName("INSTRUCTIONS")
                    .HasColumnType("clob");

                entity.Property(e => e.IntervalDays).HasColumnName("INTERVAL_DAYS");

                entity.Property(e => e.IsActive).HasColumnName("IS_ACTIVE");

                entity.Property(e => e.MaintenanceType)
                    .IsRequired()
                    .HasColumnName("MAINTENANCE_TYPE")
                    .HasColumnType("varchar2")
                    .HasMaxLength(200);

                entity.Property(e => e.NextDueDate)
                    .HasColumnName("NEXT_DUE_DATE")
                    .HasColumnType("date");

                entity.Property(e => e.Priority)
                    .IsRequired()
                    .HasColumnName("PRIORITY")
                    .HasColumnType("varchar2")
                    .HasMaxLength(10);

                entity.Property(e => e.StartDate)
                    .HasColumnName("START_DATE")
                    .HasColumnType("date");

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasColumnName("TITLE")
                    .HasColumnType("varchar2")
                    .HasMaxLength(300);
            });

            modelBuilder.Entity<PromaintainMaintenanceTasks>(entity =>
            {
                entity.ToTable("PROMAINTAIN_MAINTENANCE_TASKS", "IUSF");

                entity.HasIndex(e => e.Id)
                    .HasName("PK_PROMAINTAIN_MAINT_TASKS")
                    .IsUnique();

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.AssetId).HasColumnName("ASSET_ID");

                entity.Property(e => e.AssignedTo).HasColumnName("ASSIGNED_TO");

                entity.Property(e => e.CompletedAt)
                    .HasColumnName("COMPLETED_AT")
                    .HasColumnType("date");

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("CREATED_AT")
                    .HasColumnType("date");

                entity.Property(e => e.DueDate)
                    .HasColumnName("DUE_DATE")
                    .HasColumnType("date");

                entity.Property(e => e.MaintenanceScheduleId).HasColumnName("MAINTENANCE_SCHEDULE_ID");

                entity.Property(e => e.Remarks)
                    .HasColumnName("REMARKS")
                    .HasColumnType("clob");

                entity.Property(e => e.StartedAt)
                    .HasColumnName("STARTED_AT")
                    .HasColumnType("date");

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasColumnName("STATUS")
                    .HasColumnType("varchar2")
                    .HasMaxLength(20);

                entity.Property(e => e.UploadedDocumentPath)
                    .HasColumnName("UPLOADED_DOCUMENT_PATH")
                    .HasColumnType("varchar2")
                    .HasMaxLength(1000);
            });

            modelBuilder.Entity<PromaintainNotifications>(entity =>
            {
                entity.ToTable("PROMAINTAIN_NOTIFICATIONS", "IUSF");

                entity.HasIndex(e => e.Id)
                    .HasName("PK_PROMAINTAIN_NOTIFICATIONS")
                    .IsUnique();

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("CREATED_AT")
                    .HasColumnType("date");

                entity.Property(e => e.IsRead).HasColumnName("IS_READ");

                entity.Property(e => e.Message)
                    .HasColumnName("MESSAGE")
                    .HasColumnType("clob");

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasColumnName("TITLE")
                    .HasColumnType("varchar2")
                    .HasMaxLength(500);

                entity.Property(e => e.Type)
                    .HasColumnName("TYPE")
                    .HasColumnType("varchar2")
                    .HasMaxLength(100);

                entity.Property(e => e.UserId).HasColumnName("USER_ID");
            });

            modelBuilder.Entity<PromaintainTaskChecklistResponses>(entity =>
            {
                entity.ToTable("PROMAINTAIN_TASK_CHECKLIST_RESPONSES", "IUSF");

                entity.HasIndex(e => e.Id)
                    .HasName("PK_PROMAINTAIN_TASK_RESPONSES")
                    .IsUnique();

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ChecklistItemId).HasColumnName("CHECKLIST_ITEM_ID");

                entity.Property(e => e.Comments)
                    .HasColumnName("COMMENTS")
                    .HasColumnType("varchar2")
                    .HasMaxLength(2000);

                entity.Property(e => e.IsChecked).HasColumnName("IS_CHECKED");

                entity.Property(e => e.MaintenanceTaskId).HasColumnName("MAINTENANCE_TASK_ID");
            });

            modelBuilder.Entity<PromaintainUsers>(entity =>
            {
                entity.ToTable("PROMAINTAIN_USERS", "IUSF");

                entity.HasIndex(e => e.Email)
                    .HasName("UQ_PROMAINTAIN_USERS_EMAIL")
                    .IsUnique();

                entity.HasIndex(e => e.Id)
                    .HasName("PK_PROMAINTAIN_USERS")
                    .IsUnique();

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("CREATED_AT")
                    .HasColumnType("date");

                entity.Property(e => e.Department)
                    .HasColumnName("DEPARTMENT")
                    .HasColumnType("varchar2")
                    .HasMaxLength(200);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasColumnName("EMAIL")
                    .HasColumnType("varchar2")
                    .HasMaxLength(200);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasColumnType("varchar2")
                    .HasMaxLength(200);

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasColumnName("PASSWORD")
                    .HasColumnType("varchar2")
                    .HasMaxLength(500);

                entity.Property(e => e.Role)
                    .IsRequired()
                    .HasColumnName("ROLE")
                    .HasColumnType("varchar2")
                    .HasMaxLength(20);
            });
        }
    }
}
