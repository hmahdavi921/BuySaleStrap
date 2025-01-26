using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BuySaleStrap.Data;

public partial class BuySaleStrapContext : IdentityDbContext
{
    public BuySaleStrapContext()
    {
    }

    public BuySaleStrapContext(DbContextOptions<BuySaleStrapContext> options)
        : base(options)
    {
    }

    public  DbSet<Profile> Profiles { get; set; }

    //    //No need to this section becase  seted in program.cs
    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
    //=> optionsBuilder.UseSqlServer("Server=.;Database=BuySaleStrap;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

      

        modelBuilder.Entity<Profile>(entity =>
        {
            entity.Property(e => e.Address).HasMaxLength(256);
            entity.Property(e => e.FullName).HasMaxLength(64);
            entity.Property(e => e.PostalCode).HasMaxLength(10);
            entity.HasOne(p => p.AspNetUser)
              .WithOne()
              .HasForeignKey<Profile>(p => p.AspNetUserId)
              .IsRequired();
        });


        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
 