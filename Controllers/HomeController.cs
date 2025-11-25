using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ImageGallery.Models;

namespace ImageGallery.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly GalleryContext _context;

    public HomeController(ILogger<HomeController> logger, GalleryContext context)
    {
        _logger = logger;
        _context = context;
    }

    public IActionResult Index()
    {
        var images = _context.Images.OrderByDescending(m => m.UploadDate).ToList();
        return View(images);
    }
    public IActionResult Upload()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return RedirectToAction("Upload");

        var uniqueFilename = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
        var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
        var filepath = Path.Combine(uploadFolder, uniqueFilename);

        using (var stream = new FileStream(filepath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var metadata = new ImageMetadata
        {
            Filename = uniqueFilename,
            UploadDate = DateTime.UtcNow
        };
        _context.Images.Add(metadata);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }











    public IActionResult Privacy()
    {
        return View();
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
