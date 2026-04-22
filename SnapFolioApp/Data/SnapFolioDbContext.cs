using Microsoft.EntityFrameworkCore;
using SnapFolioApp.Models;

namespace SnapFolioApp.Data;

public class SnapFolioDbContext:DbContext
{
    public DbSet<Slider> Sliders { get; set; }
    public DbSet<Profile> Profiles { get; set; }
    public DbSet<About> Abouts { get; set; }
    public SnapFolioDbContext(DbContextOptions<SnapFolioDbContext> options) : base(options)
    {
    }
}