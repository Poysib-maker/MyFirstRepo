using Microsoft.EntityFrameworkCore;
namespace ImageGallery.Models;
public class GalleryContext : DbContext
{
    public GalleryContext(DbContextOptions<GalleryContext> options) : base(options) {}

    public DbSet<ImageMetadata> Images { get; set; }
}