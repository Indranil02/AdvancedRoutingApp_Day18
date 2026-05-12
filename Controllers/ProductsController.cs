using Microsoft.AspNetCore.Mvc;

public class ProductsController : Controller
{
    public IActionResult Details(string category, string id)
    {
        // The routing engine automatically maps URL segments to these variables
        ViewBag.Category = category;
        ViewBag.Id = id;
        return View();
    }
}