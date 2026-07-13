using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace proyecto_zoologico.Models;

public partial class ZoologicoContext : DbContext
{
    public ZoologicoContext()
    {
    }

    public ZoologicoContext(DbContextOptions<ZoologicoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Aforo_visitante> Aforo_visitantes { get; set; }

    public virtual DbSet<Alerta_salud> Alerta_saluds { get; set; }

    public virtual DbSet<Animal> Animals { get; set; }

    public virtual DbSet<Boleto> Boletos { get; set; }

    public virtual DbSet<Horario_necesidad> Horario_necesidads { get; set; }

    public virtual DbSet<Personal> Personals { get; set; }

    public virtual DbSet<Tratamiento> Tratamientos { get; set; }

    public virtual DbSet<Visita> Visita { get; set; }

    public virtual DbSet<Zona> Zonas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aforo_visitante>(entity =>
        {
            entity.HasKey(e => e.id_aforo);

            entity.ToTable("Aforo_visitante");

            entity.Property(e => e.id_aforo).ValueGeneratedNever();
            entity.Property(e => e.estado)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<Alerta_salud>(entity =>
        {
            entity.HasKey(e => e.id_alerta);

            entity.ToTable("Alerta_salud");

            entity.Property(e => e.id_alerta).ValueGeneratedNever();
            entity.Property(e => e.descripcion).HasColumnType("ntext");
            entity.Property(e => e.estado)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.fecha_hora).HasColumnType("datetime");
        });

        modelBuilder.Entity<Animal>(entity =>
        {
            entity.HasKey(e => e.id_animal);

            entity.ToTable("Animal");

            entity.Property(e => e.id_animal).ValueGeneratedNever();
            entity.Property(e => e.especie).HasMaxLength(50);
            entity.Property(e => e.estado_salud).HasMaxLength(50);
            entity.Property(e => e.fecha_ingreso).HasColumnType("datetime");
            entity.Property(e => e.fecha_nacimiento).HasColumnType("datetime");
            entity.Property(e => e.nombre).HasMaxLength(50);
            entity.Property(e => e.raza).HasMaxLength(50);
        });

        modelBuilder.Entity<Boleto>(entity =>
        {
            entity.HasKey(e => e.id_boleto);

            entity.ToTable("Boleto");

            entity.Property(e => e.id_boleto).ValueGeneratedNever();
            entity.Property(e => e.descripcion).HasMaxLength(50);
            entity.Property(e => e.estado)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Horario_necesidad>(entity =>
        {
            entity.HasKey(e => e.id_necesidad);

            entity.ToTable("Horario_necesidad");

            entity.Property(e => e.id_necesidad).ValueGeneratedNever();
            entity.Property(e => e.detalles).HasColumnType("ntext");
            entity.Property(e => e.estado)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.frecuencia).HasMaxLength(50);
            entity.Property(e => e.hora_fin).HasColumnType("datetime");
            entity.Property(e => e.hora_inicio).HasColumnType("datetime");
            entity.Property(e => e.tipo_necesidad).HasMaxLength(50);
        });

        modelBuilder.Entity<Personal>(entity =>
        {
            entity.HasKey(e => e.id_personal);

            entity.ToTable("Personal");

            entity.Property(e => e.id_personal).ValueGeneratedNever();
            entity.Property(e => e.apellido).HasMaxLength(50);
            entity.Property(e => e.contacto)
                .HasMaxLength(12)
                .IsFixedLength();
            entity.Property(e => e.contrasena)
                .HasMaxLength(500)
                .HasColumnType("nvarchar(MAX)");
            entity.Property(e => e.email)
                .HasMaxLength(200)
                .HasColumnType("nvarchar(MAX)");
            entity.Property(e => e.especialidad).HasMaxLength(50);
            entity.Property(e => e.estado)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.nombre).HasMaxLength(50);
            entity.Property(e => e.rol)
                .HasMaxLength(20)
                .IsFixedLength();
        });

        modelBuilder.Entity<Tratamiento>(entity =>
        {
            entity.HasKey(e => e.id_tratamiento);

            entity.ToTable("Tratamiento");

            entity.Property(e => e.id_tratamiento).ValueGeneratedNever();
            entity.Property(e => e.diagnostico).HasColumnType("ntext");
            entity.Property(e => e.estado)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.plan_cuidado).HasColumnType("ntext");
        });

        modelBuilder.Entity<Visita>(entity =>
        {
            entity.HasKey(e => e.id_visita);

            entity.Property(e => e.id_visita).ValueGeneratedNever();
            entity.Property(e => e.apellido).HasMaxLength(50);
            entity.Property(e => e.codigo_boleto)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.estado)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.fecha_entrada).HasColumnType("datetime");
            entity.Property(e => e.fecha_salida).HasColumnType("datetime");
            entity.Property(e => e.nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Zona>(entity =>
        {
            entity.HasKey(e => e.id_zona);

            entity.ToTable("Zona");

            entity.Property(e => e.id_zona).ValueGeneratedNever();
            entity.Property(e => e.estado)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.nombre).HasMaxLength(50);
            entity.Property(e => e.tipo_habitad).HasMaxLength(50);
            entity.Property(e => e.ubicacion).HasMaxLength(50);
        });

        // Seeding Data
        modelBuilder.Entity<Personal>().HasData(
            new Personal
            {
                id_personal = 1,
                nombre = "Admin",
                apellido = "General",
                especialidad = "Administración",
                contacto = "04121234567",
                email = "admin@zoologico.com",
                contrasena = "PrP+ZrMeO00Q+nC1ytSccRIpSvauTkdqHEBRVdRaoSE=", // Admin123!
                rol = "Administrador",
                estado = "Activo"
            }
        );

        modelBuilder.Entity<Zona>().HasData(
            new Zona { id_zona = 1, nombre = "Zona Felinos", tipo_habitad = "Terrestre", capacidad = 30, ubicacion = "Sector Norte", estado = "Activo" },
            new Zona { id_zona = 2, nombre = "Acuario", tipo_habitad = "Acuático", capacidad = 25, ubicacion = "Sector Sur", estado = "Activo" },
            new Zona { id_zona = 3, nombre = "Aviario", tipo_habitad = "Aéreo", capacidad = 15, ubicacion = "Sector Este", estado = "Activo" },
            new Zona { id_zona = 4, nombre = "Herpetario", tipo_habitad = "Terrestre", capacidad = 20, ubicacion = "Sector Oeste", estado = "Activo" },
            new Zona { id_zona = 5, nombre = "Safari Abierto", tipo_habitad = "Terrestre", capacidad = 50, ubicacion = "Sector Central", estado = "Activo" }
        );

        modelBuilder.Entity<Aforo_visitante>().HasData(
            new Aforo_visitante { id_aforo = 1, zona_id = 1, capacidad_max = 30, personas_actual = 0, estado = "Activo" },
            new Aforo_visitante { id_aforo = 2, zona_id = 2, capacidad_max = 25, personas_actual = 0, estado = "Activo" },
            new Aforo_visitante { id_aforo = 3, zona_id = 3, capacidad_max = 15, personas_actual = 0, estado = "Activo" },
            new Aforo_visitante { id_aforo = 4, zona_id = 4, capacidad_max = 20, personas_actual = 0, estado = "Activo" },
            new Aforo_visitante { id_aforo = 5, zona_id = 5, capacidad_max = 50, personas_actual = 0, estado = "Activo" }
        );

        modelBuilder.Entity<Boleto>().HasData(
            new Boleto { id_boleto = 1, nombre = "General (Adultos)", descripcion = "Entrada general para adultos", costo = 10, estado = "Activo" },
            new Boleto { id_boleto = 2, nombre = "Niños", descripcion = "Entrada para niños de 2 a 12 años", costo = 5, estado = "Activo" },
            new Boleto { id_boleto = 3, nombre = "Adultos Mayores", descripcion = "Entrada para adultos mayores de 60 años", costo = 4, estado = "Activo" }
        );

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
