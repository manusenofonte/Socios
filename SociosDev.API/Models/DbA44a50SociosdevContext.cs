using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SociosDev.API.Models;

public partial class DbA44a50SociosdevContext : DbContext
{
    public DbA44a50SociosdevContext()
    {
    }

    public DbA44a50SociosdevContext(DbContextOptions<DbA44a50SociosdevContext> options)
        : base(options)
    {
    }

    public virtual DbSet<FrequentlyQuestion> FrequentlyQuestions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FrequentlyQuestion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_frequentlyQuestions");

            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.Keywords).HasMaxLength(100);
            entity.Property(e => e.Question).HasMaxLength(200);
            entity.Property(e => e.UsersRole).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
