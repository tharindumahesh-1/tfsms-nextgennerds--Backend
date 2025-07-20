//using Microsoft.EntityFrameworkCore;
//using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
//using paymentManager.Models;
//using System.Collections.Generic;
//using System.Reflection.Emit;

//namespace paymentManager.Data
//{
//    public class ApplicationDbContext : IdentityDbContext 
//    {
//        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
//        {
//        }

//        public DbSet<AppUser> AppUsers { get; set; }

//        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

//        public DbSet<Supplier> Suppliers { get; set; }
//        public DbSet<GreenLeafData> GreenLeafData { get; set; }
//        public DbSet<Payment> Payments { get; set; }
//        public DbSet<Incentive> Incentives { get; set; }
//        public DbSet<PaymentHistory> PaymentHistory { get; set; }
//        public DbSet<DenaturedTea> DenaturedTeas { get; set; }
//        public DbSet<TeaReturn> TeaReturns { get; set; }
//        public DbSet<Invoice> Invoices { get; set; }
//        public DbSet<SupplierTotalPaymentRecord> SupplierTotalPaymentRecords { get; set; } // New DbSet

//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            base.OnModelCreating(modelBuilder);

//            modelBuilder.Entity<PasswordResetToken>()
//                .HasOne(prt => prt.User)
//                .WithMany() // Or WithMany(u => u.PasswordResetTokens) if you add a collection to AppUser
//                .HasForeignKey(prt => prt.UserId);

//            // --- Consolidated Entity Configurations ---
//            modelBuilder.Entity<Supplier>(entity =>
//            {
//                entity.HasKey(e => e.SupplierId);
//                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
//                entity.Property(e => e.Contact).HasMaxLength(20);
//                entity.Property(e => e.Email).HasMaxLength(100);
//                entity.Property(e => e.Area).HasMaxLength(200);
//                entity.Property(e => e.IsActive).HasDefaultValue(true);
//                entity.Property(e => e.JoinDate).HasDefaultValueSql("GETDATE()");
//                entity.Property(e => e.BankAccount).HasMaxLength(50);
//            });

//            modelBuilder.Entity<GreenLeafData>(entity =>
//            {
//                entity.HasKey(e => e.Id);
//                entity.Property(e => e.Weight).HasColumnType("decimal(18,2)").IsRequired();
//                entity.Property(e => e.SupplierId).IsRequired();
//                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
//                entity.HasOne(g => g.Supplier)
//                    .WithMany(s => s.GreenLeafData)
//                    .HasForeignKey(g => g.SupplierId)
//                    .OnDelete(DeleteBehavior.Restrict);
//            });

//            modelBuilder.Entity<Payment>(entity =>
//            {
//                entity.HasKey(e => e.PaymentId);
//                entity.Property(e => e.LeafWeight).HasColumnType("decimal(18,2)");
//                entity.Property(e => e.Rate).HasColumnType("decimal(18,2)");
//                entity.Property(e => e.GrossAmount).HasColumnType("decimal(18,2)");
//                entity.Property(e => e.IncentiveAddition).HasColumnType("decimal(18,2)").HasDefaultValue(0);
//                entity.Property(e => e.NetAmount).HasColumnType("decimal(18,2)");
//                entity.Property(e => e.PaymentMethod).IsRequired().HasMaxLength(20);
//                entity.Property(e => e.CreatedBy).HasMaxLength(100);
//                entity.Property(e => e.PaymentDate).IsRequired();
//                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
//                entity.HasOne(p => p.Supplier)
//                    .WithMany(s => s.Payments)
//                    .HasForeignKey(p => p.SupplierId)
//                    .OnDelete(DeleteBehavior.Restrict);
//            });

//            modelBuilder.Entity<Incentive>(entity =>
//            {
//                entity.HasKey(e => e.IncentiveId);
//                entity.Property(e => e.QualityBonus).HasColumnType("decimal(18,2)").HasDefaultValue(0);
//                entity.Property(e => e.LoyaltyBonus).HasColumnType("decimal(18,2)").HasDefaultValue(0);
//                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
//                // Merged: New fields for tracking usage
//                entity.Property(e => e.UsedAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
//                entity.Property(e => e.BalanceAmount).HasColumnType("decimal(18,2)");
//                entity.Property(e => e.Month).IsRequired().HasMaxLength(7); // Format: YYYY-MM
//                entity.HasOne(i => i.Supplier)
//                    .WithMany(s => s.Incentives)
//                    .HasForeignKey(i => i.SupplierId)
//                    .OnDelete(DeleteBehavior.Restrict);
//            });

//            modelBuilder.Entity<PaymentHistory>(entity =>
//            {
//                entity.HasKey(e => e.HistoryId);
//                entity.Property(e => e.PaymentId).IsRequired(false); // PaymentId is now nullable
//                entity.Property(e => e.SupplierId).IsRequired();
//                entity.Property(e => e.Action).IsRequired().HasMaxLength(50);
//                entity.Property(e => e.Details).HasMaxLength(500);
//                entity.Property(e => e.ActionDate).HasDefaultValueSql("GETDATE()");

//                // Configure foreign key for PaymentId, allowing nulls
//                entity.HasOne(h => h.Payment)
//                    .WithMany(p => p.PaymentHistories)
//                    .HasForeignKey(h => h.PaymentId)
//                    .OnDelete(DeleteBehavior.Cascade)
//                    .IsRequired(false); // Allow nulls for PaymentId
//            });

//            modelBuilder.Entity<DenaturedTea>(entity =>
//            {
//                entity.HasKey(e => e.Id);
//                entity.Property(e => e.TeaGrade).IsRequired().HasMaxLength(50);
//                entity.Property(e => e.QuantityKg).HasColumnType("decimal(18,2)");
//                entity.Property(e => e.Reason).IsRequired().HasMaxLength(500);
//                entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(100);
//                entity.Property(e => e.Date).IsRequired();
//                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
//                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
//            });

//            modelBuilder.Entity<TeaReturn>(entity =>
//            {
//                entity.HasKey(e => e.Id);
//                entity.Property(e => e.Season).IsRequired().HasMaxLength(100);
//                entity.Property(e => e.GardenMark).IsRequired().HasMaxLength(100);
//                entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(100);
//                entity.Property(e => e.KilosReturned).HasColumnType("decimal(18,2)");
//                entity.Property(e => e.Reason).IsRequired().HasMaxLength(500);
//                entity.Property(e => e.ReturnDate).IsRequired();
//                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
//                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
//            });

//            modelBuilder.Entity<Invoice>(entity =>
//            {
//                entity.HasKey(e => e.Id);
//                entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(100);
//                entity.Property(e => e.Season).IsRequired().HasMaxLength(100);
//                entity.Property(e => e.GardenMark).IsRequired().HasMaxLength(100);
//                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
//                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
//                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
//            });

//            modelBuilder.Entity<SupplierTotalPaymentRecord>(entity =>
//            {
//                entity.HasKey(e => e.Id);
//                entity.Property(e => e.SupplierId).IsRequired();
//                entity.Property(e => e.SupplierName).IsRequired().HasMaxLength(100);
//                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)").IsRequired();
//                entity.Property(e => e.Status).IsRequired().HasMaxLength(20); // "Pending", "Done", "Undone"
//                entity.Property(e => e.PaymentMethod).HasMaxLength(50); // New: PaymentMethod
//                entity.Property(e => e.BankAccount).HasMaxLength(50);
//                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
//                entity.HasOne(e => e.Supplier)
//                    .WithMany() // No direct collection on Supplier for these records
//                    .HasForeignKey(e => e.SupplierId)
//                    .OnDelete(DeleteBehavior.Restrict);
//            });

//            // --- Indexes for better performance ---
//            modelBuilder.Entity<Payment>(e =>
//            {
//                e.HasIndex(p => p.PaymentDate).HasDatabaseName("IX_Payment_PaymentDate");
//                e.HasIndex(p => p.SupplierId).HasDatabaseName("IX_Payment_SupplierId");
//                e.HasIndex(p => p.PaymentMethod).HasDatabaseName("IX_Payment_PaymentMethod");
//            });

//            modelBuilder.Entity<Incentive>(e =>
//            {
//                e.HasIndex(i => i.SupplierId).HasDatabaseName("IX_Incentive_SupplierId");
//                e.HasIndex(i => i.Month).HasDatabaseName("IX_Incentive_Month");
//            });

//            modelBuilder.Entity<GreenLeafData>(e =>
//            {
//                e.HasIndex(g => g.SupplierId).HasDatabaseName("IX_GreenLeafData_SupplierId");
//                e.HasIndex(g => g.CreatedDate).HasDatabaseName("IX_GreenLeafData_CreatedDate");
//            });

//            modelBuilder.Entity<PaymentHistory>(e =>
//            {
//                e.HasIndex(h => h.PaymentId).HasDatabaseName("IX_PaymentHistory_PaymentId");
//                e.HasIndex(h => h.ActionDate).HasDatabaseName("IX_PaymentHistory_ActionDate");
//                e.HasIndex(h => h.SupplierId).HasDatabaseName("IX_PaymentHistory_SupplierId"); // New index
//            });

//            modelBuilder.Entity<SupplierTotalPaymentRecord>(e =>
//            {
//                e.HasIndex(s => s.SupplierId).HasDatabaseName("IX_SupplierTotalPaymentRecord_SupplierId");
//                e.HasIndex(s => s.Status).HasDatabaseName("IX_SupplierTotalPaymentRecord_Status");
//            });
//        }
//    }
//}
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using paymentManager.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace paymentManager.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<GreenLeafData> GreenLeafData { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Incentive> Incentives { get; set; }
        public DbSet<PaymentHistory> PaymentHistory { get; set; }
        public DbSet<DenaturedTea> DenaturedTeas { get; set; }
        public DbSet<TeaReturn> TeaReturns { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<SupplierTotalPaymentRecord> SupplierTotalPaymentRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PasswordResetToken>()
                .HasOne(prt => prt.User)
                .WithMany()
                .HasForeignKey(prt => prt.UserId);

            // --- Consolidated Entity Configurations ---
            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.HasKey(e => e.SupplierId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                //entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.BankAccount).HasMaxLength(50);
            });

            modelBuilder.Entity<GreenLeafData>(entity =>
            {
                entity.HasKey(e => e.Id);
                // Updated to support both weight types
                entity.Property(e => e.NormalTeaLeafWeight).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(e => e.GoldenTipTeaLeafWeight).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                // Keep old Weight column for backward compatibility if needed
                entity.Property(e => e.SupplierId).IsRequired();
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
                entity.HasOne(g => g.Supplier)
                    .WithMany(s => s.GreenLeafData)
                    .HasForeignKey(g => g.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.PaymentId);
                // Updated to support both weight types
                entity.Property(e => e.NormalTeaLeafWeight).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.GoldenTipTeaLeafWeight).HasColumnType("decimal(18,2)").IsRequired();
                // Keep old LeafWeight column for backward compatibility if needed
                entity.Property(e => e.Rate).HasColumnType("decimal(18,2)");
                entity.Property(e => e.GrossAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.IncentiveAddition).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(e => e.NetAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.PaymentMethod).IsRequired().HasMaxLength(20);
                entity.Property(e => e.CreatedBy).HasMaxLength(100);
                entity.Property(e => e.PaymentDate).IsRequired();
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
                entity.HasOne(p => p.Supplier)
                    .WithMany(s => s.Payments)
                    .HasForeignKey(p => p.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Incentive>(entity =>
            {
                entity.HasKey(e => e.IncentiveId);
                entity.Property(e => e.QualityBonus).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(e => e.LoyaltyBonus).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Month).IsRequired().HasMaxLength(7);
                entity.HasOne(i => i.Supplier)
                    .WithMany(s => s.Incentives)
                    .HasForeignKey(i => i.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PaymentHistory>(entity =>
            {
                entity.HasKey(e => e.HistoryId);
                entity.Property(e => e.PaymentId).IsRequired(false);
                entity.Property(e => e.SupplierId).IsRequired();
                entity.Property(e => e.Action).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Details).HasMaxLength(500);
                entity.Property(e => e.ActionDate).HasDefaultValueSql("GETDATE()");
                entity.HasOne(h => h.Payment)
                    .WithMany(p => p.PaymentHistories)
                    .HasForeignKey(h => h.PaymentId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired(false);
            });

            modelBuilder.Entity<DenaturedTea>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TeaGrade).IsRequired().HasMaxLength(50);
                entity.Property(e => e.QuantityKg).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Reason).IsRequired().HasMaxLength(500);
                entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Date).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<TeaReturn>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Season).IsRequired().HasMaxLength(100);
                entity.Property(e => e.GardenMark).IsRequired().HasMaxLength(100);
                entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(100);
                entity.Property(e => e.KilosReturned).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Reason).IsRequired().HasMaxLength(500);
                entity.Property(e => e.ReturnDate).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Season).IsRequired().HasMaxLength(100);
                entity.Property(e => e.GardenMark).IsRequired().HasMaxLength(100);
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<SupplierTotalPaymentRecord>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SupplierId).IsRequired();
                entity.Property(e => e.SupplierName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
                entity.Property(e => e.PaymentMethod).HasMaxLength(50);
                entity.Property(e => e.BankAccount).HasMaxLength(50);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
                entity.HasOne(e => e.Supplier)
                    .WithMany()
                    .HasForeignKey(e => e.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // --- Indexes for better performance ---
            modelBuilder.Entity<Payment>(e =>
            {
                e.HasIndex(p => p.PaymentDate).HasDatabaseName("IX_Payment_PaymentDate");
                e.HasIndex(p => p.SupplierId).HasDatabaseName("IX_Payment_SupplierId");
                e.HasIndex(p => p.PaymentMethod).HasDatabaseName("IX_Payment_PaymentMethod");
            });

            modelBuilder.Entity<Incentive>(e =>
            {
                e.HasIndex(i => i.SupplierId).HasDatabaseName("IX_Incentive_SupplierId");
                e.HasIndex(i => i.Month).HasDatabaseName("IX_Incentive_Month");
            });

            modelBuilder.Entity<GreenLeafData>(e =>
            {
                e.HasIndex(g => g.SupplierId).HasDatabaseName("IX_GreenLeafData_SupplierId");
                e.HasIndex(g => g.CreatedDate).HasDatabaseName("IX_GreenLeafData_CreatedDate");
            });

            modelBuilder.Entity<PaymentHistory>(e =>
            {
                e.HasIndex(h => h.PaymentId).HasDatabaseName("IX_PaymentHistory_PaymentId");
                e.HasIndex(h => h.ActionDate).HasDatabaseName("IX_PaymentHistory_ActionDate");
                e.HasIndex(h => h.SupplierId).HasDatabaseName("IX_PaymentHistory_SupplierId");
            });

            modelBuilder.Entity<SupplierTotalPaymentRecord>(e =>
            {
                e.HasIndex(s => s.SupplierId).HasDatabaseName("IX_SupplierTotalPaymentRecord_SupplierId");
                e.HasIndex(s => s.Status).HasDatabaseName("IX_SupplierTotalPaymentRecord_Status");
            });
        }
    }
}
