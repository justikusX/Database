using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Database;

public partial class Lab1DbContext : DbContext
{
    public Lab1DbContext()
    {
    }

    public Lab1DbContext(DbContextOptions<Lab1DbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Group> Groups { get; set; }

    public virtual DbSet<Lector> Lectors { get; set; }

    public virtual DbSet<Progress> Progresses { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=TeacherPC;Initial Catalog=Lab1DB;User ID=user14;Password=user14;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Group>(entity =>
        {
            entity.HasKey(e => e.CodeGroup).HasName("Groups_PK");

            entity.Property(e => e.CodeGroup)
                .ValueGeneratedNever()
                .HasColumnName("Code_group");
            entity.Property(e => e.NameGroup)
                .HasMaxLength(16)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Name_group");
            entity.Property(e => e.NameSpeciality)
                .HasMaxLength(16)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Name_speciality");
            entity.Property(e => e.NumCourse).HasColumnName("Num_course");
        });

        modelBuilder.Entity<Lector>(entity =>
        {
            entity.HasKey(e => e.CodeLector).HasName("Lectors_PK");

            entity.Property(e => e.CodeLector)
                .ValueGeneratedNever()
                .HasColumnName("Code_lector");
            entity.Property(e => e.Date).HasColumnName("Date_");
            entity.Property(e => e.NameLector)
                .HasMaxLength(16)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Name_lector");
            entity.Property(e => e.Post)
                .HasMaxLength(16)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Science)
                .HasMaxLength(16)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Progress>(entity =>
        {
            entity.HasKey(e => e.CodeProgress).HasName("Progress_PK");

            entity.ToTable("Progress");

            entity.Property(e => e.CodeProgress)
                .ValueGeneratedNever()
                .HasColumnName("Code_progress");
            entity.Property(e => e.CodeLector).HasColumnName("Code_lector");
            entity.Property(e => e.CodeStud).HasColumnName("Code_stud");
            entity.Property(e => e.CodeSubject).HasColumnName("Code_subject");
            entity.Property(e => e.DateExam).HasColumnName("Date_exam");

            entity.HasOne(d => d.CodeLectorNavigation).WithMany(p => p.Progresses)
                .HasForeignKey(d => d.CodeLector)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Progress_Lectors_FK");

            entity.HasOne(d => d.CodeStudNavigation).WithMany(p => p.Progresses)
                .HasForeignKey(d => d.CodeStud)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Progress_Students_FK");

            entity.HasOne(d => d.CodeSubjectNavigation).WithMany(p => p.Progresses)
                .HasForeignKey(d => d.CodeSubject)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Progress_Subjects_FK");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.CodeStud).HasName("Students_PK");

            entity.Property(e => e.CodeStud)
                .ValueGeneratedNever()
                .HasColumnName("Code_stud");
            entity.Property(e => e.CodeGroup).HasColumnName("Code_group");
            entity.Property(e => e.Lastname)
                .HasMaxLength(16)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Phone).HasColumnType("numeric(10, 0)");
            entity.Property(e => e.Surname)
                .HasMaxLength(16)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.CodeGroupNavigation).WithMany(p => p.Students)
                .HasForeignKey(d => d.CodeGroup)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Students_Groups_FK");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.CodeSubject).HasName("Subjects_PK");

            entity.Property(e => e.CodeSubject)
                .ValueGeneratedNever()
                .HasColumnName("Code_subject");
            entity.Property(e => e.CountHours).HasColumnName("Count_hours");
            entity.Property(e => e.NameSubject)
                .HasMaxLength(16)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Name_subject");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
