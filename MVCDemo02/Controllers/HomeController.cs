using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVCDemo03.Models;
using MVCDemo03.Services.Interfaces;
using System.Diagnostics;

namespace MVCDemo03.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IAnalyticsService _analyticsService;

        public HomeController(IAnalyticsService analyticsService)
        {
           _analyticsService = analyticsService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            return View(await _analyticsService.GetAnalyticsDataAsync(ct));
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
}
