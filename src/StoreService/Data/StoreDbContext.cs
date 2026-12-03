using Microsoft.EntityFrameworkCore;

namespace StoreService.Data;

public class StoreDbContext(DbContextOptions options) : DbContext(options)
{
    
}