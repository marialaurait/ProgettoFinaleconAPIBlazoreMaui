using System;
using System.Collections.Generic;
using DatiCondivisi.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public partial class ScuolaDbContext : DbContext
{
    public ScuolaDbContext()
    {
    }

    public ScuolaDbContext(DbContextOptions<ScuolaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Aule> Aule { get; set; }

    public virtual DbSet<Corsi> Corsi { get; set; }

    public virtual DbSet<Docenti> Docenti { get; set; }

    public virtual DbSet<DocentiCorsi> DocentiCorsi { get; set; }

    public virtual DbSet<Iscrizioni> Iscrizioni { get; set; }
    public virtual DbSet<Lezioni> Lezioni { get; set; }

    public virtual DbSet<Prova> Prova { get; set; }

    public virtual DbSet<Studenti> Studenti { get; set; }
    public virtual DbSet<VwAAula> VwAAulas { get; set; }

    public virtual DbSet<VwCorsi> VwCorsis { get; set; }

    public virtual DbSet<VwCorsiStato> VwCorsiStatos { get; set; }

    public virtual DbSet<VwStudenti> VwStudentis { get; set; }

    public virtual DbSet<VwStudentiStato> VwStudentiStatos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=LAPTOP-KTBHCCJK\\SQLEXPRESS;Initial Catalog=ScuolaDB;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aule>(entity =>
        {
            entity.HasKey(e => e.AulaId).HasName("PK__Aule__A8529A18FBF8907D");

            entity.ToTable("Aule");

            entity.Property(e => e.AulaId).HasColumnName("AulaID");
            entity.Property(e => e.NomeAula).HasMaxLength(150);
        });

        modelBuilder.Entity<Corsi>(entity =>
        {
            entity.HasKey(e => e.CorsoId).HasName("PK__Corsi__9F217D0B216D3A87");

            entity.ToTable("Corsi");

            entity.Property(e => e.CorsoId).HasColumnName("CorsoID");
            entity.Property(e => e.Descrizione).HasMaxLength(250);
            entity.Property(e => e.Nome).HasMaxLength(250);
        });

        modelBuilder.Entity<Docenti>(entity =>
        {
            entity.HasKey(e => e.DocenteId).HasName("PK__Docenti__9CB7A9418C7DECDC");

            entity.ToTable("Docenti");

            entity.HasIndex(e => e.Email, "UQ__Docenti__A9D105346A953473").IsUnique();

            entity.Property(e => e.DocenteId).HasColumnName("DocenteID");
            entity.Property(e => e.Cognome).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Nome).HasMaxLength(50);
            entity.Property(e => e.Specializzazione).HasMaxLength(100);
        });

        modelBuilder.Entity<DocentiCorsi>(entity =>
        {
            entity.HasKey(e => e.DocenteCorsoId).HasName("PK__DocentiC__C9279E54D2253A51");

            entity.ToTable("DocentiCorsi");

            entity.Property(e => e.DocenteCorsoId).HasColumnName("DocenteCorsoID");
            entity.Property(e => e.CorsoId).HasColumnName("CorsoID");
            entity.Property(e => e.DocenteId).HasColumnName("DocenteID");

            entity.HasOne(d => d.Corso).WithMany(p => p.DocentiCorsis)
                .HasForeignKey(d => d.CorsoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DocentiCo__Corso__6C190EBB");

            entity.HasOne(d => d.Docente).WithMany(p => p.DocentiCorsis)
                .HasForeignKey(d => d.DocenteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DocentiCo__Docen__6B24EA82");
        });

        modelBuilder.Entity<Iscrizioni>(entity =>
        {
            entity.HasKey(e => e.IscrizioniId).HasName("PK__Iscrizio__0D4ED5657DD33603");

            entity.ToTable("Iscrizioni");

            entity.Property(e => e.IscrizioniId).HasColumnName("IscrizioniID");
            entity.Property(e => e.CorsoId).HasColumnName("CorsoID");
            entity.Property(e => e.StudenteId).HasColumnName("StudenteID");

            entity.HasOne(d => d.Corso).WithMany(p => p.Iscrizionis)
                .HasForeignKey(d => d.CorsoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Iscrizion__Corso__59063A47");

            entity.HasOne(d => d.Studente).WithMany(p => p.Iscrizionis)
                .HasForeignKey(d => d.StudenteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Iscrizion__Stude__5812160E");
        });

        modelBuilder.Entity<Lezioni>(entity =>
        {
            entity.HasKey(e => e.LezioneId).HasName("PK__Lezioni__5244DD292B73F0E0");

            entity.ToTable("Lezioni");

            entity.Property(e => e.LezioneId).HasColumnName("LezioneID");
            entity.Property(e => e.AulaId).HasColumnName("AulaID");
            entity.Property(e => e.CorsoId).HasColumnName("CorsoID");

            entity.HasOne(d => d.Aula).WithMany(p => p.Lezionis)
                .HasForeignKey(d => d.AulaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Lezioni__AulaID__5CD6CB2B");

            entity.HasOne(d => d.Corso).WithMany(p => p.Lezionis)
                .HasForeignKey(d => d.CorsoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Lezioni__CorsoID__5BE2A6F2");
        });

        modelBuilder.Entity<Prova>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__prova__3214EC27655192E8");

            entity.ToTable("prova");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Nome).HasMaxLength(250);
        });

        modelBuilder.Entity<Studenti>(entity =>
        {
            entity.HasKey(e => e.StudenteId).HasName("PK__Studenti__EBE2AD8DC2D110E8");

            entity.ToTable("Studenti");

            entity.HasIndex(e => e.Telefono, "UQ__Studenti__4EC50480F1FE0C7A").IsUnique();

            entity.HasIndex(e => e.CodiceFiscale, "UQ__Studenti__86E1BBF7470528ED").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Studenti__A9D10534F41D7A0B").IsUnique();

            entity.Property(e => e.StudenteId).HasColumnName("StudenteID");
            entity.Property(e => e.CodiceFiscale)
                .HasMaxLength(16)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Cognome).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Nome).HasMaxLength(50);
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwAAula>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwA_Aula");

            entity.Property(e => e.AulaId)
                .ValueGeneratedOnAdd()
                .HasColumnName("AulaID");
            entity.Property(e => e.NomeAula).HasMaxLength(150);
        });

        modelBuilder.Entity<VwCorsi>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_Corsi");

            entity.Property(e => e.CorsoId)
                .ValueGeneratedOnAdd()
                .HasColumnName("CorsoID");
            entity.Property(e => e.Crediti).HasMaxLength(30);
            entity.Property(e => e.DescrizioneCorso).HasMaxLength(250);
            entity.Property(e => e.NomeDelCorso)
                .HasMaxLength(250)
                .HasColumnName("Nome del Corso");
        });

        modelBuilder.Entity<VwCorsiStato>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_Corsi_Stato");

            entity.Property(e => e.Nome).HasMaxLength(250);
            entity.Property(e => e.StatoCorso)
                .HasMaxLength(14)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwStudenti>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_Studenti");

            entity.Property(e => e.CodiceFiscale)
                .HasMaxLength(16)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DataNascita).HasMaxLength(30);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.NomeStudente)
                .HasMaxLength(101)
                .HasColumnName("Nome Studente");
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwStudentiStato>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_Studenti_Stato");

            entity.Property(e => e.NomeStudente)
                .HasMaxLength(101)
                .HasColumnName("Nome Studente");
            entity.Property(e => e.Stato)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("stato");
            entity.Property(e => e.StudenteId)
                .ValueGeneratedOnAdd()
                .HasColumnName("StudenteID");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
