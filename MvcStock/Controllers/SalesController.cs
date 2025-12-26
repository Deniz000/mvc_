using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MvcStock.Models.Entity;

namespace MvcStock.Controllers
{
    public class SalesController : Controller
    {
        mvcDbStokEntities db = new mvcDbStokEntities(); 
        // GET: Sales
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult NewSales()
        {
            return View();
        }
        [HttpPost]
        public ActionResult NewSales(Satislar satis)
        {
            var values = db.Satislar.Add(satis);
            db.SaveChanges();
            return View(values);
        }
    }
}