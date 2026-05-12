using Microsoft.AspNetCore.Mvc;

public class AdminController : Controller
{
    public IActionResult Dashboard()
    {
        // Dynamic Routing: Serve different content based on role
        if (User.IsInRole("Admin"))
        {
            return View("AdminDashboard"); 
        }
        else
            return RedirectToAction("Index", "Home");
        }
    }
