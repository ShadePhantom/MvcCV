using MvcCV.Models.Entity;
using MvcCV.Repositories;
using System.Web.Mvc;

namespace MvcCV.Controllers
{
    public class EgitimController : Controller
    {
         EgitimRepository repo = new EgitimRepository();
        public ActionResult Index()
        {
            var egitim= repo.List();
            return View(egitim);
        }
        [HttpGet]
        public ActionResult EgitimEkle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult EgitimEkle(TblEgitimlerim p)
        {
            if (!ModelState.IsValid) 
            {
              return View("EgitimEkle");
            }
           repo.TAdd(p);
           return  RedirectToAction("Index");
        }
        public ActionResult EgitimSil(int id)
        {
            var egitim = repo.Find(x=>x.ID == id);
            repo.TRemove(egitim);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult EgitimDuzenle(int id) { 

            var egitim =repo.Find(x=>x.ID == id);
            return View(egitim);
        }
        [HttpPost]
        public ActionResult EgitimDuzenle(TblEgitimlerim p)
        {
            if (!ModelState.IsValid)
            {
                return View("EgitimDuzenle");
            }
            var egitim = repo.Find(x => x.ID == p.ID);
            egitim.Baslik = p.Baslik;
            egitim.AltBaslik1 = p.AltBaslik1;
            egitim.AltBaslik2 = p.AltBaslik2;
            egitim.GNO =p.GNO;
            egitim.Tarih =p.Tarih;
            repo.TUpdate(egitim);
            return RedirectToAction("Index");
        }
    }
}