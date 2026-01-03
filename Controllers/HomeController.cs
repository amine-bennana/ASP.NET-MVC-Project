using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CafeRestaurant.Models;
using CafeRestaurant.Data;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CafeRestaurant.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;
    private readonly List<MenuItem> _menuItems;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
        _menuItems = _context.MenuItems.Include(m => m.Category).ToList();
    }

    public IActionResult Index()
    {
        var featuredItems = _menuItems.Take(3).ToList();
        return View(featuredItems);
    }

    public IActionResult Menu()
    {
        var menuByCategory = _menuItems
            .GroupBy(item => item.Category?.Name ?? "Other")
            .OrderBy(g => g.Key)
            .ToDictionary(g => g.Key, g => g.ToList());
            
        return View(menuByCategory);
    }

    public IActionResult About()
    {
        var aboutInfo = new AboutViewModel
        {
            Title = "Our Story",
            Description = "Welcome to Cafe Delight, where every cup tells a story. Established in 2020, we've been serving the finest coffee and homemade pastries to our beloved customers.",
            Hours = new List<string>
            {
                "Monday - Friday: 7:00 AM - 8:00 PM",
                "Saturday: 8:00 AM - 9:00 PM",
                "Sunday: 8:00 AM - 6:00 PM"
            }
        };
        
        return View(aboutInfo);
    }

    [HttpGet]
    public IActionResult Contact()
    {
        var contactInfo = new ContactViewModel
        {
            Address = "123 Coffee Street, Cityville, 10001",
            Phone = "(555) 123-4567",
            Email = "info@cafedelight.com",
            MapEmbedUrl = "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3022.2152091793737!2d-73.98784492459365!3d40.75798547133239!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x0%3A0x0!2zNDDCsDQ1JzI4LjciTiA3M8KwNTknMTMuNyJX!5e0!3m2!1sen!2sus!4v1234567890123!5m2!1sen!2sus"
        };
        
        return View(contactInfo);
    }

    [HttpPost]
    public IActionResult Contact([FromBody] ContactMessage message)
    {
        _logger.LogInformation("Contact form submitted. Name: {Name}, Email: {Email}", message?.Name, message?.Email);

        if (ModelState.IsValid)
        {
            try
            {
                _context.ContactMessages.Add(message);
                _context.SaveChanges();
                _logger.LogInformation("Contact message saved successfully with ID: {Id}", message.Id);
                return Json(new { success = true, message = "Message sent successfully!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving contact message to database.");
                return Json(new { success = false, message = "An internal error occurred while saving your message." });
            }
        }

        var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
        _logger.LogWarning("Invalid contact form submission: {Errors}", string.Join(", ", errors));
        return Json(new { success = false, message = "Failed to send message. Please check your inputs." });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
