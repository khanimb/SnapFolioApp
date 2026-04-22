using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SnapFolioApp.Data;
using SnapFolioApp.Models;
using SnapFolioApp.ViewModels;

namespace SnapFolioApp.Controllers;

public class HomeController(SnapFolioDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var slider = await context.Sliders.FirstOrDefaultAsync();
        var profile = await context.Profiles.FirstOrDefaultAsync();
        var about = await context.Abouts.FirstOrDefaultAsync();
        var homeVm = new HomeVm
        {
            Slider = slider,
            Profile = profile,
            About = about
        };
        return View(homeVm);
    }

}