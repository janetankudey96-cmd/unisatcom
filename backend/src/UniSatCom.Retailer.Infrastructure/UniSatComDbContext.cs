using Microsoft.EntityFrameworkCore;

namespace UniSatCom.Retailer.Infrastructure;

/// <summary>
/// Empty infrastructure context for schema/migration preparation. No business entities or tables are registered.
/// </summary>
public sealed class UniSatComDbContext(DbContextOptions<UniSatComDbContext> options) : DbContext(options);
