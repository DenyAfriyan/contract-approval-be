using ContractApprovalBE.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ContractApprovalBE.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.HasKey(contract => contract.Id);
            entity.HasIndex(contract => contract.ContractNumber)
                .IsUnique();
            entity.Property(contract => contract.ContractNumber)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(contract => contract.CustomerName)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(contract => contract.ContractValue)
                .HasColumnType("decimal(18,2)");
            entity.Property(contract => contract.Status)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(contract => contract.CreatedAt)
                .IsRequired();
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(auditLog => auditLog.Id);
            entity.Property(auditLog => auditLog.CorrelationId)
                .HasMaxLength(100);
            entity.Property(auditLog => auditLog.FunctionName)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(auditLog => auditLog.Action)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(auditLog => auditLog.Username)
                .IsRequired()
                .HasMaxLength(256);
            entity.Property(auditLog => auditLog.OldStatus)
                .HasMaxLength(20);
            entity.Property(auditLog => auditLog.NewStatus)
                .HasMaxLength(20);
            entity.Property(auditLog => auditLog.RequestBodySummary)
                .HasMaxLength(1000);
            entity.Property(auditLog => auditLog.Result)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(auditLog => auditLog.ErrorMessage)
                .HasMaxLength(1000);
            entity.Property(auditLog => auditLog.Timestamp)
                .IsRequired();
            entity.Property(auditLog => auditLog.CreatedAt)
                .IsRequired();
        });
    }
}
