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

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(TeamDetails team)
        {
            team.Name = team.Name?.Trim() ?? "";
            team.Country = team.Country?.Trim() ?? "";

            TeamMethods teamMethods = new TeamMethods();
            string error = "";

            int i = teamMethods.InsertTeam(team, out error);
            if (i == 1)
                return RedirectToAction("Index");

            ViewBag.error = error;
            return View(team);
            
        }
    }
    
}
