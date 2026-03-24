using System;
using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    // See Udemy chapter 12
    public DbSet<AppUser> Users { get; set; }
}
