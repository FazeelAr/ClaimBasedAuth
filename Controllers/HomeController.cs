using System.Diagnostics;
using ClaimBasedAuth.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClaimBasedAuth.Controllers
{
    public class HomeController : Controller
    {
        [Authorize(Policy = "Free Access")]
        public IActionResult Index()
        {
            return View();
        }
        [Authorize(Policy= "Premium Access")]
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
}
