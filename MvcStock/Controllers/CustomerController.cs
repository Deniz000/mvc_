using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MvcStock.Models.Entity;

namespace MvcStock.Controllers
{
    public class CustomerController : Controller
    {
        // GET: Customer
        mvcDbStokEntities db = new mvcDbStokEntities();
        public ActionResult SelectMethod(string p)
        {
            var degerler = from m in db.Musteriler select m;
            if (!string.IsNullOrEmpty(p))
            {
                degerler = degerler.Where(m => m.MusteriAd.Contains(p));
            }
            return View(degerler.ToList());
        }
        [HttpGet]
        public ActionResult NewCustomer()
        {
            return View();
        }
        [HttpPost]
        public ActionResult NewCustomer(Musteriler musteri)
        {
            /**
             * ModelState, Controller’ın içinde duran bir sözlük (Dictionary)’tür.
             * Ama sıradan bir key–value değil; şunu tutar:
             * “Formdan gelen her alanın değeri, doğru bağlandı mı, hata var mı?”
             *Yani:
             *ModelState = Model’in sağlık raporu
             * **/
            if (!ModelState.IsValid)
            {
                return View("NewCustomer");
            }
            db.Musteriler.Add(musteri);
            db.SaveChanges();
            return RedirectToAction("SelectMethod");
        }
        public ActionResult Delete(int id)
        {
            var musteri = db.Musteriler.Find(id);
            db.Musteriler.Remove(musteri);
            db.SaveChanges();
            return RedirectToAction("SelectMethod");
        }
        public ActionResult Update(Musteriler musteri)
        {
            var mst = db.Musteriler.Find(musteri.MusteriID);
            mst.MusteriAd = musteri.MusteriAd;
            mst.MusteriSoyad = musteri.MusteriSoyad;
            db.SaveChanges();
            return RedirectToAction("SelectMethod");
        }
        public ActionResult GetCustomer(int id)
        {
            var musteri = db.Musteriler.Find(id);
            return View("GetCustomer", musteri);
        }
    }
}