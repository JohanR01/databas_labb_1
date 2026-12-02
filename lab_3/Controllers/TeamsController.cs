using Microsoft.AspNetCore.Mvc;
using lab_3.Models;
using Microsoft.AspNetCore.Routing.Tree;

namespace lab_3.Controllers
{
    public class TeamsController : Controller
    {
        // GET: TeamsController
        public ActionResult Index()
        {
            TeamMethods teamMethods = new TeamMethods();
            string error = "";

            List<TeamDetails> teams = teamMethods.GetTeams(out error);
            ViewBag.error = error;
            return View(teams);
        }
    }
}
