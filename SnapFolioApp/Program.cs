using Microsoft.EntityFrameworkCore;
using SnapFolioApp.Data;
using SnapFolioApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var confg = builder.Configuration;
builder.Services.AddDbContext<SnapFolioDbContext>(options =>
    options.UseSqlServer(confg.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Apply pending migrations automatically
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<SnapFolioDbContext>();
    dbContext.Database.Migrate();

    // Seed data if tables are empty
    if (!dbContext.Sliders.Any())
    {
        var slider = new Slider
        {
            Title = "Creative <span>Designer</span> & Web Developer",
            Name = "Alexander Chen",
            Profession = "Full Stack Developer | UI/UX Designer",
            Description = "Transforming ideas into stunning digital experiences with cutting-edge technology and creative excellence.",
            ImageUrl = "profile-2.webp",
            ButtonLink = "#portfolio"
        };
        dbContext.Sliders.Add(slider);
    }

    if (!dbContext.Profiles.Any())
    {
        var profile = new Profile
        {
            Name = "Alexander Chen",
            Title = "Full Stack Developer",
            ImageUrl = "profile-square-3.webp",
            Email = "alexander@example.com",
            PhoneNumber = "+1 (555) 123-4567",
            Location = "San Francisco, CA"
        };
        dbContext.Profiles.Add(profile);
    }

    if (!dbContext.Abouts.Any())
    {
        var about = new About
        {
            Title = "About Me",
            Description = "I'm a passionate full-stack developer with 8+ years of experience creating beautiful, functional web applications. I combine technical expertise with creative problem-solving to deliver exceptional digital solutions.",
            Completed = "120+",
            Experience = "8+",
            Satisfaction = "99%",
            Specialization = "Web Development & UI/UX",
            ExperienceLevel = "Senior Developer",
            Education = "BS in Computer Science",
            Languages = "English, Mandarin, Spanish"
        };
        dbContext.Abouts.Add(about);
    }

    dbContext.SaveChanges();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();