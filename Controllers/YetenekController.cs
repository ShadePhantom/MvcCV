using MvcCV.Models.Entity;
using MvcCV.Repositories;
using System.Linq;
using System.Web.Mvc;

namespace MvcCV.Controllers
{
    public class YetenekController : Controller
    {
         YetenekRepository repo = new YetenekRepository();   
        public ActionResult Index()
        {
            var degerler = repo.List();
            return View(degerler);
        }
        [HttpGet]
        public ActionResult YeniYetenek() 
        { 
          return View();    
        }
        [HttpPost]
        public ActionResult YeniYetenek(TblYeteneklerim p)
        {
            repo.TAdd(p);
            return RedirectToAction("Index");
        }
        public ActionResult YetenekSil(int id)
        {
            var t =  repo.Find(x => x.ID == id);
            repo.TRemove(t);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult YetenekDuzenle(int id)
        {
            var t = repo.Find(x => x.ID == id);
            return View(t);
        }
        [HttpPost]
        public ActionResult YetenekDuzenle(TblYeteneklerim p)
        {
            var t = repo.Find(x => x.ID == p.ID);
            t.Yetenek =p.Yetenek;
            t.Oran =p.Oran;
            repo.TUpdate(t);
            return RedirectToAction("Index");
        }
    }
}