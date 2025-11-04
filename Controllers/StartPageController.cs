using Microsoft.AspNetCore.Mvc;
using EPiServer.Web.Mvc;
using OptimizelyExperiment.Models.Pages;


namespace OptimizelyExperiment.Controllers
{
    public class StartPageController : PageController<StartPage>
    {
        public IActionResult Index(StartPage currentPage)
        {
            return View(currentPage);
        }
    }
}
