using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.Web.Controllers
{
    public class ArtistsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
