using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;
using MvcStock.Models.Entity;
using System.Data.Entity;


namespace MvcStock.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        mvcDbStokEntities db = new mvcDbStokEntities();
        public ActionResult GetAll()
        {
            var urunler = db.Urunler.ToList();
            return View(urunler);
        }
        [HttpGet]
        public ActionResult NewProduct()
        {
            List<SelectListItem> degerler = (from i in db.Kategoriler.ToList()
                                             select new SelectListItem
                                             {
                                                 Text = i.KategoriAd,
                                                 Value = i.KategoriID.ToString()
                                             }).ToList();
            ViewBag.dgr = degerler;
            return View();
        }
        [HttpPost]
        public ActionResult NewProduct(Urunler urun)
        {
            if (!ModelState.IsValid)
            {
                return View("NewProduct");
            }
            var ctg = db.Kategoriler.Where(m => m.KategoriID == urun.UrunKategori).FirstOrDefault();
            urun.UrunKategori = ctg.KategoriID;
            urun.Kategoriler = ctg; db.Urunler.Add(urun);
            db.SaveChanges();
            return RedirectToAction("GetAll");
        }
        public ActionResult Delete(int id)
        {
            var urun = db.Urunler.Find(id);
            db.Urunler.Remove(urun);
            db.SaveChanges();
            return RedirectToAction("GetAll");
        }
        [HttpGet]
        public ActionResult Update(int id)
        {
            PutInViewBag();
            var urun = db.Urunler.Find(id);
            return View("UpdateProduct", urun);
        }
        [HttpPost]
        public ActionResult Update(Urunler urun)
        {
            PutInViewBag();
            if (!ModelState.IsValid)
            {
                return View("UpdateProduct");
            }
            var urun1 = db.Urunler.Find(urun.UrunID);
            urun1.UrunAd = urun.UrunAd;
            urun1.Marka = urun.Marka;
            urun1.Stock = urun.Stock;
            urun1.Fiyat = urun.Fiyat;
            var ctg = db.Kategoriler.Where(m => m.KategoriID == urun.UrunKategori).FirstOrDefault();
            urun1.UrunKategori = ctg.KategoriID;
            db.SaveChanges();
            return RedirectToAction("GetAll");
        }
        private void PutInViewBag()
        {
            List<SelectListItem> degerler = (from i in db.Kategoriler.ToList()
                                             select new SelectListItem
                                             {
                                                 Text = i.KategoriAd,
                                                 Value = i.KategoriID.ToString()
                                             }).ToList();  //kategori listesini çekip viewbag ile view a gönderiyoruz
            // böylece dropdownlistte kategoriler görünecek
            ViewBag.dgr = degerler;
        }
       public ActionResult GetProduct(int id)
        {
            PutInViewBag();
            var urun = db.Urunler.Find(id);
            return View("GetProduct", urun);
        }
        public ActionResult AddStock(Urunler urun)
        {
            var ctg = db.Kategoriler.Where(m => m.KategoriID == urun.Kategoriler.KategoriID).FirstOrDefault();
            urun.Kategoriler = ctg;
            db.Urunler.Add(urun);
            return RedirectToAction("GetAll");
        }

    }
}