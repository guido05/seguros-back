using Domain.Entities;
using Domain.Entities.Aseguradora;
using Domain.Entities.Cliente;
using Domain.Entities.Cuota_poliza;
using Domain.Entities.Estado_cuota;
using Domain.Entities.Estado_poliza;
using Domain.Entities.Estado_siniestro;
using Domain.Entities.Marca;
using Domain.Entities.Modelo;
using Domain.Entities.Poliza;
using Domain.Entities.Referencia_externa;
using Domain.Entities.Siniestro;
using Domain.Entities.Tipo_cobertura;
using Domain.Entities.Tipo_poliza;
using Domain.Entities.Tipo_seguro;
using Domain.Entities.Tipo_siniestro;
using Domain.Entities.Tipo_vehiculo;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<ClienteEntity> Clientes { get; set; }
        public DbSet<TipoSeguro> TiposSeguro { get; set; }
        public DbSet<TipoVehiculoEntity> TiposVehiculo { get; set; }
        public DbSet<TipoCobertura> TiposCobertura { get; set; }
        public DbSet<TipoPoliza> TiposPoliza { get; set; }
        public DbSet<EstadoPoliza> EstadosPoliza { get; set; }
        public DbSet<MarcaEntity> Marcas { get; set; }
        public DbSet<ModeloEntity> Modelos { get; set; }
        public DbSet<ReferenciaExterna> ReferenciasExternas { get; set; }
        public DbSet<AseguradoraEntity> Aseguradoras { get; set; }
        public DbSet<VehiculoEntity> Vehiculos { get; set; }
        public DbSet<PolizaEntity> Polizas { get; set; }
        public DbSet<EstadoCuotaEntity> EstadosCuota { get; set; }
        public DbSet<CuotaPolizaEntity> CuotasPoliza { get; set; }
        public DbSet<TipoSiniestroEntity> TiposSiniestro { get; set; }
        public DbSet<EstadoSiniestroEntity> EstadosSiniestro { get; set; }
        public DbSet<SiniestroEntity> Siniestros { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            // TipoVehiculo
            modelBuilder.Entity<TipoVehiculoEntity>().HasData(
                new TipoVehiculoEntity { Id = 1, Nombre = "Auto" },
                new TipoVehiculoEntity { Id = 2, Nombre = "Moto" },
                new TipoVehiculoEntity { Id = 3, Nombre = "Camioneta / SUV" },
                new TipoVehiculoEntity { Id = 4, Nombre = "Vehículo Comercial" },
                new TipoVehiculoEntity { Id = 5, Nombre = "Vehículo de Colección" }
            );

            // TipoCobertura
            modelBuilder.Entity<TipoCobertura>().HasData(
                new TipoCobertura { Id = 1, Nombre = "Responsabilidad Civil", Descripcion = "Cubre daños a terceros. Obligatorio por ley." },
                new TipoCobertura { Id = 2, Nombre = "Terceros Completo", Descripcion = "RC + robo e incendio total." },
                new TipoCobertura { Id = 3, Nombre = "Terceros Completo Plus", Descripcion = "RC + robo e incendio total/parcial + cristales." },
                new TipoCobertura { Id = 4, Nombre = "Todo Riesgo", Descripcion = "Cobertura total incluyendo daños propios." },
                new TipoCobertura { Id = 5, Nombre = "Todo Riesgo con Franquicia", Descripcion = "Todo riesgo con monto fijo a cargo del asegurado." }
            );

            // TipoSeguro (combinaciones válidas)
            modelBuilder.Entity<TipoSeguro>().HasData(
                // Auto - todas las coberturas
                new TipoSeguro { Id = 1, TipoVehiculoId = 1, TipoCoberturaId = 1 },
                new TipoSeguro { Id = 2, TipoVehiculoId = 1, TipoCoberturaId = 2 },
                new TipoSeguro { Id = 3, TipoVehiculoId = 1, TipoCoberturaId = 3 },
                new TipoSeguro { Id = 4, TipoVehiculoId = 1, TipoCoberturaId = 4 },
                new TipoSeguro { Id = 5, TipoVehiculoId = 1, TipoCoberturaId = 5 },
                // Moto
                new TipoSeguro { Id = 6, TipoVehiculoId = 2, TipoCoberturaId = 1 },
                new TipoSeguro { Id = 7, TipoVehiculoId = 2, TipoCoberturaId = 2 },
                new TipoSeguro { Id = 8, TipoVehiculoId = 2, TipoCoberturaId = 4 },
                // Camioneta / SUV
                new TipoSeguro { Id = 9, TipoVehiculoId = 3, TipoCoberturaId = 1 },
                new TipoSeguro { Id = 10, TipoVehiculoId = 3, TipoCoberturaId = 2 },
                new TipoSeguro { Id = 11, TipoVehiculoId = 3, TipoCoberturaId = 3 },
                new TipoSeguro { Id = 12, TipoVehiculoId = 3, TipoCoberturaId = 4 },
                new TipoSeguro { Id = 13, TipoVehiculoId = 3, TipoCoberturaId = 5 },
                // Vehículo Comercial
                new TipoSeguro { Id = 14, TipoVehiculoId = 4, TipoCoberturaId = 1 },
                new TipoSeguro { Id = 15, TipoVehiculoId = 4, TipoCoberturaId = 2 },
                new TipoSeguro { Id = 16, TipoVehiculoId = 4, TipoCoberturaId = 4 },
                // Vehículo de Colección
                new TipoSeguro { Id = 17, TipoVehiculoId = 5, TipoCoberturaId = 1 },
                new TipoSeguro { Id = 18, TipoVehiculoId = 5, TipoCoberturaId = 4 }
            );

            // ── SEED: TipoPoliza ───────────────────────────
            modelBuilder.Entity<TipoPoliza>().HasData(
                new TipoPoliza { Id = 1, Nombre = "Individual", Descripcion = "Un vehículo, un asegurado." },
                new TipoPoliza { Id = 2, Nombre = "Flota", Descripcion = "Múltiples vehículos bajo una sola póliza." },
                new TipoPoliza { Id = 3, Nombre = "Por Cuotas", Descripcion = "Pago mensual, trimestral o semestral." },
                new TipoPoliza { Id = 4, Nombre = "Contado", Descripcion = "Pago anual único con descuento." },
                new TipoPoliza { Id = 5, Nombre = "Endoso", Descripcion = "Modificación de una póliza existente (cambio de vehículo, datos, cobertura)" }
            );

            // ── SEED: EstadoPoliza ─────────────────────────
            modelBuilder.Entity<EstadoPoliza>().HasData(
                new EstadoPoliza { Id = 1, Nombre = "Vigente", Descripcion = "Póliza activa y al día." },
                new EstadoPoliza { Id = 2, Nombre = "Por Vencer", Descripcion = "Vence en los próximos 30 días." },
                new EstadoPoliza { Id = 3, Nombre = "Vencida", Descripcion = "Expiró sin renovar." },
                new EstadoPoliza { Id = 4, Nombre = "Suspendida", Descripcion = "Suspendida por deuda en cuotas." },
                new EstadoPoliza { Id = 5, Nombre = "Cancelada", Descripcion = "Dada de baja definitiva." },
                new EstadoPoliza { Id = 6, Nombre = "En Renovación", Descripcion = "En proceso de renovación." }
            );

            modelBuilder.Entity<EstadoCuotaEntity>().HasData(
                new EstadoCuotaEntity { Id = 1, Nombre = "Pendiente", Descripcion = "Cuota aún no vencida ni pagada." },
                new EstadoCuotaEntity { Id = 2, Nombre = "Pagada", Descripcion = "Cuota abonada por el cliente." },
                new EstadoCuotaEntity { Id = 3, Nombre = "Vencida", Descripcion = "Cuota impaga que superó su fecha de vencimiento." }
            );

            // TipoSiniestro
            modelBuilder.Entity<TipoSiniestroEntity>().HasData(
                new TipoSiniestroEntity { Id = 1, Nombre = "Choque", Descripcion = "Colisión con otro vehículo u objeto." },
                new TipoSiniestroEntity { Id = 2, Nombre = "Robo", Descripcion = "Sustracción total del vehículo." },
                new TipoSiniestroEntity { Id = 3, Nombre = "Rotura de cristales", Descripcion = "Daño en parabrisas, lunetas o ventanillas." },
                new TipoSiniestroEntity { Id = 4, Nombre = "Incendio", Descripcion = "Daño total o parcial por fuego." },
                new TipoSiniestroEntity { Id = 5, Nombre = "Granizo", Descripcion = "Daño por caída de granizo." }
            );

            // EstadoSiniestro
            modelBuilder.Entity<EstadoSiniestroEntity>().HasData(
                new EstadoSiniestroEntity { Id = 1, Nombre = "Iniciado", Descripcion = "Siniestro recién denunciado." },
                new EstadoSiniestroEntity { Id = 2, Nombre = "En proceso", Descripcion = "Siniestro en trámite ante la aseguradora." },
                new EstadoSiniestroEntity { Id = 3, Nombre = "Liquidado", Descripcion = "Siniestro resuelto con pago liquidado." },
                new EstadoSiniestroEntity { Id = 4, Nombre = "Rechazado", Descripcion = "Siniestro rechazado por la aseguradora." }
            );

            modelBuilder.Entity<SiniestroEntity>().HasIndex(s => s.NroExpediente).IsUnique()
                .HasFilter("NroExpediente IS NOT NULL");
            modelBuilder.Entity<ReferenciaExterna>().HasIndex(r => new { r.Origen, r.TipoEntidad, r.ExternalId }).IsUnique();
            modelBuilder.Entity<PolizaEntity>().HasIndex(p => p.NroPoliza).IsUnique();
            modelBuilder.Entity<CuotaPolizaEntity>().HasIndex(c => new { c.PolizaId, c.NroCuota }).IsUnique();

        }
    }
}
