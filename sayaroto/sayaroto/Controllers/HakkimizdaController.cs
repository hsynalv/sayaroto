using sayaroto.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static sayaroto.Models.Hakkimizda;

namespace sayaroto.Controllers
{
    public class HakkimizdaController : Controller
    {
        // GET: Hakkimizda
        public ActionResult Index()
        {
            EntityDb db = new EntityDb();
            Hakkimizda hkmzda = db.Hakkimizdas.FirstOrDefault(x => x.isActive);
            if (hkmzda != null)
            {
                return View(hkmzda);
            }
            else
            {
                return RedirectToAction("index", "Home");
            }
        }
        public PartialViewResult GetHakkimizda()
        {
            EntityDb db = new EntityDb();
            Hakkimizda hkmzda = db.Hakkimizdas.FirstOrDefault(x => x.isActive && !x.isDelete);
            return PartialView("partials/_GetHakkimizda", hkmzda);
        }
    }
}