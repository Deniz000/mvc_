using MvcStock.Models.Entity;
using PagedList;
using PagedList.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
namespace MvcStock.Controllers
{
    public class CategoryController : Controller
    {
        // GET: Category
        mvcDbStokEntities db = new mvcDbStokEntities();
        public ActionResult MyIndex(int page = 1)
        { 
            //var values = db.Kategoriler.ToList();
            var degerler = db.Kategoriler.OrderBy(x => x.KategoriID).ToPagedList(page, 4); // (kaçıncı sayfadan başlasın, kaç öğe olsun)
            return View(degerler);
        }
        public ActionResult Delete(int id, int page = 1)
        {
            var category = db.Kategoriler.Find(id);
            db.Kategoriler.Remove(category);
            db.SaveChanges();
            return RedirectToAction("MyIndex", new { page = page });
        }

        [HttpGet]  //işlem yapmazsam sayfayı geri döndür
        public ActionResult NewCategory()
        {
            return View();
        }
        [HttpPost]  //ben butona yazınca gerçekleştir
        public ActionResult NewCategory(Kategoriler kategori)
        {
            if(!ModelState.IsValid)
            {
                return View("NewCategory");
            }
            db.Kategoriler.Add(kategori);
            db.SaveChanges();
            return RedirectToAction("MyIndex");
        }
        public ActionResult Update(Kategoriler kategori)
        {
            var ctg = db.Kategoriler.Find(kategori.KategoriID);
            ctg.KategoriAd = kategori.KategoriAd;
            db.SaveChanges();
            return RedirectToAction("MyIndex");
        }
        public ActionResult GetCategory(int id)
        {
            var kategori = db.Kategoriler.Find(id);
            return View("GetCategory", kategori);
        }
    }
}