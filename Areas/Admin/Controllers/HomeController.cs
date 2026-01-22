using Awesome.DAL;
using Awesome.Models;
using Microsoft.AspNetCore.Mvc;

namespace Awesome.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        
        public async Task<IActionResult> Index()
        {
          
            return View();
        }
    }
}
