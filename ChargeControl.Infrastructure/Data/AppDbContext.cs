using ChargeControl.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace ChargeControl.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Responsible> Responsibles => Set<Responsible>();
    public DbSet<CostCenter> CostCenters => Set<CostCenter>();
    public DbSet<PaymentPlan> PaymentPlans => Set<PaymentPlan>();
    public DbSet<Charge> Charges => Set<Charge>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Responsible>(responsible =>
        {
            responsible.ToTable("responsibles");
            responsible.HasKey(r => r.Id);
            responsible.Property(r => r.Name).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<CostCenter>(costCenter =>
        {
            costCenter.ToTable("cost_centers");
            costCenter.HasKey(c => c.Id);
            costCenter.Property(c => c.Name).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<PaymentPlan>(paymentPlan =>
        {
            paymentPlan.ToTable("payment_plans");
            paymentPlan.HasKey(plan => plan.Id);

            paymentPlan.Property(plan => plan.TotalAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            paymentPlan.HasOne(plan => plan.Responsible)
                .WithMany()
                .HasForeignKey(plan => plan.ResponsibleId)
                .OnDelete(DeleteBehavior.Restrict);

            paymentPlan.HasOne(plan => plan.CostCenter)
                .WithMany()
                .HasForeignKey(plan => plan.CostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            paymentPlan.HasMany(plan => plan.Charges)
                .WithOne(plan => plan.PaymentPlan)
                .HasForeignKey(plan => plan.PaymentPlanId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Charge>(charge =>
        {
            charge.ToTable("charges");
            charge.HasKey(c => c.Id);

            charge.Property(c => c.Amount)
                .HasPrecision(18, 2)
                .IsRequired();

            charge.Property(c => c.DueDate)
                .HasColumnType("date")
                .IsRequired();

            charge.Property(c => c.Code)
                .HasMaxLength(50)
                .IsRequired();

            charge.HasMany(c => c.Payments)
                .WithOne(c => c.Charge)
                .HasForeignKey(c => c.ChargeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Payment>(payment =>
        {
            payment.ToTable("payments");
            payment.HasKey(p => p.Id);

            payment.Property(p => p.Amount)
                .HasPrecision(18, 2)
                .IsRequired();

            payment.Property(p => p.PaidAtUtc)
                .IsRequired();
        });
    }
}
