using System;
using System.Collections.Generic;
using Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Database;

public partial class BlagochinnyyContext : DbContext
{
    public BlagochinnyyContext()
    {
        
        Database.EnsureCreated();
    }

    public BlagochinnyyContext(DbContextOptions<BlagochinnyyContext> options)
        : base(options)
    {
         
        Database.EnsureCreated();
        
    }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Country> Country { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Data Source=TeacherPC;Initial Catalog=Blagochinnyy;User ID=user14;Password=user14;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);


}

