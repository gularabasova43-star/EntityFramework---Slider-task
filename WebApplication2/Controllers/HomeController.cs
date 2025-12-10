using Microsoft.AspNetCore.Mvc;
using System.CodeDom;
using System.Diagnostics;
using WebApplication2.Data;
using WebApplication2.Models;


namespace WebApplication2.Controllers
{
    public class HomeController : Controller
    {
        private  readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }
       
        public IActionResult Index()
        {
           List<Slider> sliders = _context.Sliders.ToList();
            return View(sliders);
        }

      
    }
}
