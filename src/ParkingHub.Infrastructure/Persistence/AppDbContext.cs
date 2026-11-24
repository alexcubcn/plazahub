using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Domain.Auth;
using ParkingHub.Domain.Community;
using ParkingHub.Domain.Garita;
using ParkingHub.Domain.Parkings;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.SharedKernel;

namespace ParkingHub.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Parking> Parkings => Set<Parking>();
    public DbSet<ModuloParking> ModulosParking => Set<ModuloParking>();
    public DbSet<ConfiguracionTurnos> ConfiguracionesTurnos => Set<ConfiguracionTurnos>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<InvitacionRegistro> InvitacionesRegistro => Set<InvitacionRegistro>();
    public DbSet<PropietarioProfile> Propietarios => Set<PropietarioProfile>();
    public DbSet<PlazaParking> PlazasParking => Set<PlazaParking>();
    public DbSet<CaracteristicasPlaza> CaracteristicasPlaza => Set<CaracteristicasPlaza>();
    public DbSet<FotoPlaza> FotosPlaza => Set<FotoPlaza>();
    public DbSet<PlanoParking> PlanosParking => Set<PlanoParking>();
    public DbSet<AnuncioVenta> AnunciosVenta => Set<AnuncioVenta>();
    public DbSet<ContactoInteresCompra> ContactosInteresCompra => Set<ContactoInteresCompra>();
    public DbSet<SolicitudAlquiler> SolicitudesAlquiler => Set<SolicitudAlquiler>();
    public DbSet<ContratoAlquiler> ContratosAlquiler => Set<ContratoAlquiler>();
    public DbSet<PagoAlquiler> PagosAlquiler => Set<PagoAlquiler>();
    public DbSet<Turno> Turnos => Set<Turno>();
    public DbSet<ConceptoComunidad> ConceptosComunidad => Set<ConceptoComunidad>();
    public DbSet<PagoComunidad> PagosComunidad => Set<PagoComunidad>();
    public DbSet<ConfiguracionComunidad> ConfiguracionesComunidad => Set<ConfiguracionComunidad>();
    public DbSet<Comunicado> Comunicados => Set<Comunicado>();
    public DbSet<LecturaComunicado> LecturasComunicado => Set<LecturaComunicado>();
    public DbSet<Reunion> Reuniones => Set<Reunion>();
    public DbSet<AsistenciaReunion> AsistenciasReunion => Set<AsistenciaReunion>();
    public DbSet<DocumentoComunidad> DocumentosComunidad => Set<DocumentoComunidad>();
    public DbSet<VersionDocumento> VersionesDocumento => Set<VersionDocumento>();
    public DbSet<DirectorioContacto> DirectorioContactos => Set<DirectorioContacto>();
    public DbSet<Incidencia> Incidencias => Set<Incidencia>();
    public DbSet<AdjuntoIncidencia> AdjuntosIncidencia => Set<AdjuntoIncidencia>();
    public DbSet<ComentarioIncidencia> ComentariosIncidencia => Set<ComentarioIncidencia>();
    public DbSet<SugerenciaQueja> SugerenciasQuejas => Set<SugerenciaQueja>();
    public DbSet<CategoriaGasto> CategoriasGasto => Set<CategoriaGasto>();
    public DbSet<GastoComunidad> GastosComunidad => Set<GastoComunidad>();
    public DbSet<DiaGarita> DiasGarita => Set<DiaGarita>();
    public DbSet<FranjaGarita> FranjasGarita => Set<FranjaGarita>();
    public DbSet<VisitaGarita> VisitasGarita => Set<VisitaGarita>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    entry.Entity.UpdatedAt = now;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    break;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
