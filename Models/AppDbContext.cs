using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace VillageOutbreakAPI.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DailyReport> DailyReports { get; set; }

    public virtual DbSet<OutbreakPrediction> OutbreakPredictions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Village> Villages { get; set; }

    public virtual DbSet<VillageCase> VillageCases { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder){}
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DailyReport>(entity =>
        {
            entity.HasKey(e => e.ReportId).HasName("PK__daily_re__779B7C5828DE8BD6");

            entity.ToTable("daily_reports", tb =>
                {
                    tb.HasTrigger("trg_UpdateLagFeaturesOnInsert");
                    tb.HasTrigger("trg_UpdateVillageEnvRisk");
                });

            entity.Property(e => e.ReportId).HasColumnName("report_id");
            entity.Property(e => e.CholeraCases)
                .HasDefaultValue(0)
                .HasColumnName("cholera_cases");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.DiarrheaCases)
                .HasDefaultValue(0)
                .HasColumnName("diarrhea_cases");
            entity.Property(e => e.Humidity).HasColumnName("humidity");
            entity.Property(e => e.RecordedAt)
                .HasDefaultValueSql("(CONVERT([date],getdate()))")
                .HasColumnName("recorded_at");
            entity.Property(e => e.Saturation)
                .HasDefaultValue(0.0)
                .HasColumnName("saturation");
            entity.Property(e => e.Temp).HasColumnName("temp");
            entity.Property(e => e.TyphoidCases)
                .HasDefaultValue(0)
                .HasColumnName("typhoid_cases");
            entity.Property(e => e.VillageId).HasColumnName("village_id");
            entity.Property(e => e.WaterPh).HasColumnName("water_ph");

            entity.HasOne(d => d.Village).WithMany(p => p.DailyReports)
                .HasForeignKey(d => d.VillageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_daily_reports_villages");
        });

        modelBuilder.Entity<OutbreakPrediction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__outbreak__3213E83FBC76A660");

            entity.ToTable("outbreak_predictions");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.PredictionDate)
                .HasDefaultValueSql("(CONVERT([date],getdate()))")
                .HasColumnName("prediction_date");
            entity.Property(e => e.Probability).HasColumnName("probability");
            entity.Property(e => e.RiskLevel)
                .HasMaxLength(10)
                .HasColumnName("risk_level");
            entity.Property(e => e.VillageId).HasColumnName("village_id");

            entity.HasOne(d => d.Village).WithMany(p => p.OutbreakPredictions)
                .HasForeignKey(d => d.VillageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_predictions_villages");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__users__B9BE370FA5AB73EA");

            entity.ToTable("users");

            entity.HasIndex(e => e.PhoneNumber, "UQ__users__A1936A6B70EAA796").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(15)
                .HasColumnName("phone_number");
            entity.Property(e => e.Role)
                .HasMaxLength(10)
                .HasDefaultValue("citizen")
                .HasColumnName("role");
            entity.Property(e => e.VillageId).HasColumnName("village_id");

            entity.HasOne(d => d.Village).WithMany(p => p.Users)
                .HasForeignKey(d => d.VillageId)
                .HasConstraintName("FK_users_villages");
        });

        modelBuilder.Entity<Village>(entity =>
        {
            entity.HasKey(e => e.VillageId).HasName("PK__villages__71031D95AFFD448C");

            entity.ToTable("villages");

            entity.Property(e => e.VillageId).HasColumnName("village_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.EnvRisk)
                .HasDefaultValue(0.0)
                .HasColumnName("env_risk");
            entity.Property(e => e.IsMonsoon)
                .HasDefaultValue(false)
                .HasColumnName("is_monsoon");
            entity.Property(e => e.Latitude)
                .HasColumnType("decimal(10, 6)")
                .HasColumnName("latitude");
            entity.Property(e => e.Longitude)
                .HasColumnType("decimal(10, 6)")
                .HasColumnName("longitude");
            entity.Property(e => e.Month).HasColumnName("month");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Population).HasColumnName("population");
            entity.Property(e => e.Saturation)
                .HasDefaultValue(0.0)
                .HasColumnName("saturation");
            entity.Property(e => e.VillageCasesId).HasColumnName("village_cases_id");

            entity.HasOne(d => d.VillageCases).WithMany(p => p.Villages)
                .HasForeignKey(d => d.VillageCasesId)
                .HasConstraintName("FK_villages_village_cases");
        });

        modelBuilder.Entity<VillageCase>(entity =>
        {
            entity.HasKey(e => e.VillageCasesId).HasName("PK__village___B7D65F75C236049A");

            entity.ToTable("village_cases");

            entity.Property(e => e.VillageCasesId).HasColumnName("village_cases_id");
            entity.Property(e => e.CholeraCases)
                .HasDefaultValue(0)
                .HasColumnName("cholera_cases");
            entity.Property(e => e.DiarrheaCases)
                .HasDefaultValue(0)
                .HasColumnName("diarrhea_cases");
            entity.Property(e => e.Lag14dCholera)
                .HasDefaultValue(0)
                .HasColumnName("lag_14d_cholera");
            entity.Property(e => e.Lag14dDiarrhea)
                .HasDefaultValue(0)
                .HasColumnName("lag_14d_diarrhea");
            entity.Property(e => e.Lag14dTyphoid)
                .HasDefaultValue(0)
                .HasColumnName("lag_14d_typhoid");
            entity.Property(e => e.Lag30dCholera)
                .HasDefaultValue(0)
                .HasColumnName("lag_30d_cholera");
            entity.Property(e => e.Lag30dDiarrhea)
                .HasDefaultValue(0)
                .HasColumnName("lag_30d_diarrhea");
            entity.Property(e => e.Lag30dTyphoid)
                .HasDefaultValue(0)
                .HasColumnName("lag_30d_typhoid");
            entity.Property(e => e.Lag7dCholera)
                .HasDefaultValue(0)
                .HasColumnName("lag_7d_cholera");
            entity.Property(e => e.Lag7dDiarrhea)
                .HasDefaultValue(0)
                .HasColumnName("lag_7d_diarrhea");
            entity.Property(e => e.Lag7dTyphoid)
                .HasDefaultValue(0)
                .HasColumnName("lag_7d_typhoid");
            entity.Property(e => e.TyphoidCases)
                .HasDefaultValue(0)
                .HasColumnName("typhoid_cases");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
