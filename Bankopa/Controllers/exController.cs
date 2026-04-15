using Microsoft.AspNetCore.Mvc;

namespace Bankopa.Controllers
{
    public class exController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Tabs()
        {
            return View();
        }
        public IActionResult Accordion()
        {
            return View();
        }
		public IActionResult Card()
		{
			return View();
		}
		public IActionResult Graph()
		{
			return View();
		}
	}
}
