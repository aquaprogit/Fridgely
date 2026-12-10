using Microsoft.EntityFrameworkCore;

namespace Fridgely.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options);
