using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LoanManagmentWbeApi.Models;

public partial class LoanManagementDbContext : DbContext
{
    public LoanManagementDbContext()
    {
    }

    public LoanManagementDbContext(DbContextOptions<LoanManagementDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<FeedbackQuestion> FeedbackQuestions { get; set; }

    public virtual DbSet<FeedbackResponse> FeedbackResponses { get; set; }

    public virtual DbSet<HelpItem> HelpItems { get; set; }

    public virtual DbSet<LoanRequest> LoanRequests { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Verification> Verifications { get; set; }

    public virtual DbSet<VwLoanSummary> VwLoanSummaries { get; set; }

    public virtual DbSet<VwVerificationDetail> VwVerificationDetails { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-AE5BRKB\\SQLEXPRESS;Initial Catalog=LoanManagementDB;Integrated Security=True; Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FeedbackQuestion>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PK__Feedback__0DC06FAC0427FBE0");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.QuestionText).HasMaxLength(300);
        });

        modelBuilder.Entity<FeedbackResponse>(entity =>
        {
            entity.HasKey(e => e.ResponseId).HasName("PK__Feedback__1AAA646C35127B1E");

            entity.Property(e => e.Answer).HasMaxLength(500);
            entity.Property(e => e.SubmittedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Customer).WithMany(p => p.FeedbackResponses)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FeedbackResponses_Customer");

            entity.HasOne(d => d.Question).WithMany(p => p.FeedbackResponses)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FeedbackResponses_Question");
        });

        modelBuilder.Entity<HelpItem>(entity =>
        {
            entity.HasKey(e => e.HelpItemId).HasName("PK__HelpItem__6FFB68A91CC2F0E3");

            entity.Property(e => e.Answer).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Question).HasMaxLength(300);
        });

        modelBuilder.Entity<LoanRequest>(entity =>
        {
            entity.HasKey(e => e.LoanRequestId).HasName("PK__LoanRequ__F948002BA1D43FAD");

            entity.HasIndex(e => e.AssignedOfficerId, "IX_LoanRequests_AssignedOfficerId");

            entity.HasIndex(e => e.CustomerId, "IX_LoanRequests_CustomerId");

            entity.HasIndex(e => e.Status, "IX_LoanRequests_Status");

            entity.Property(e => e.Amount).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.BgvStatus)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EmploymentType).HasMaxLength(50);
            entity.Property(e => e.LoanType).HasMaxLength(50);
            entity.Property(e => e.MonthlyIncome).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.Purpose).HasMaxLength(255);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.AssignedOfficer).WithMany(p => p.LoanRequestAssignedOfficers)
                .HasForeignKey(d => d.AssignedOfficerId)
                .HasConstraintName("FK_LoanRequests_Officer");

            entity.HasOne(d => d.Customer).WithMany(p => p.LoanRequestCustomers)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LoanRequests_Customer");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4CC969EB24");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105342F5E938E").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(15);
            entity.Property(e => e.Role).HasMaxLength(20);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");
        });

        modelBuilder.Entity<Verification>(entity =>
        {
            entity.HasKey(e => e.VerificationId).HasName("PK__Verifica__306D4907D3AC0EEC");

            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.Recommendation).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.VerificationType).HasMaxLength(20);

            entity.HasOne(d => d.LoanRequest).WithMany(p => p.Verifications)
                .HasForeignKey(d => d.LoanRequestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Verifications_LoanRequest");

            entity.HasOne(d => d.Officer).WithMany(p => p.Verifications)
                .HasForeignKey(d => d.OfficerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Verifications_Officer");
        });

        modelBuilder.Entity<VwLoanSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_LoanSummary");

            entity.Property(e => e.Amount).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.AssignedOfficer).HasMaxLength(100);
            entity.Property(e => e.BgvStatus).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.CustomerEmail).HasMaxLength(150);
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.LoanStatus).HasMaxLength(20);
            entity.Property(e => e.LoanType).HasMaxLength(50);
        });

        modelBuilder.Entity<VwVerificationDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_VerificationDetail");

            entity.Property(e => e.Amount).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.LoanType).HasMaxLength(50);
            entity.Property(e => e.OfficerName).HasMaxLength(100);
            entity.Property(e => e.Recommendation).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.VerificationStatus).HasMaxLength(20);
            entity.Property(e => e.VerificationType).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
