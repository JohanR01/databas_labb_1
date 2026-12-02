using Microsoft.AspNetCore.Mvc;
using lab_3.Models;

namespace lab_3.Controllers
{
    public class TeamsController : Controller
    {
        // GET: TeamsController
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        
        public ActionResult CreateTeam(TeamDetails team)
        {


            return View();
        }

    }
}
