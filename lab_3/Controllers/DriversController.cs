using Microsoft.AspNetCore.Mvc;
using lab_3.Models;
using Microsoft.AspNetCore.Routing.Tree;

namespace lab_3.Controllers
{
    public class DriversController : Controller
    {
        // GET: DriverController
        public ActionResult Index()
        {
            DriversMethods DriverMethods = new DriversMethods();
            string error = "";

            List<DriversDetails> drivers = DriverMethods.GetDrivers(out error);
            ViewBag.error = error;
            return View(drivers);
        }
    }
}
