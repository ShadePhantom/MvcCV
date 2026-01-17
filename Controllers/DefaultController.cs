using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MvcCV.Models.Entity;

namespace MvcCV.Controllers
{
    [AllowAnonymous]
    public class DefaultController : Controller
    {
        // GET: Default
        Dbo_CVEntities db = new Dbo_CVEntities();
        public ActionResult Index()
        {
            var degerler = db.TblHakkimda.ToList();
            return View(degerler);
        }
        public PartialViewResult SosyalMedya()
        {
            var sosyalMedya = db.TblSosyalMedya.Where(x => x.Durum == true).ToList();
            return PartialView(sosyalMedya);
        }
        public PartialViewResult Deneyim()
        {
            var degerler = db.TblDeneyimlerim.ToList();
            return PartialView(degerler);
        }
        public PartialViewResult Egitimlerim()
        {
            var degerler = db.TblEgitimlerim.ToList();
            return PartialView(degerler);
        }
        public PartialViewResult Yeteneklerim()
        {
            var degerler = db.TblYeteneklerim.ToList();
            return PartialView(degerler);
        }
        public PartialViewResult Hobilerim()
        {
            var degerler = db.TblHobilerim.ToList();
            return PartialView(degerler);
        }
        public PartialViewResult Sertifikalarim()
        {
            var degerler = db.TblSertifikalarim.ToList();
            return PartialView(degerler);
        }
        [HttpGet]
        public PartialViewResult Iletisim()
        {
            return PartialView();
        }
        [HttpPost]
        public PartialViewResult Iletisim(Tbliletisim t)
        {
            t.Tarih =DateTime.Parse(DateTime.Now.ToString());
            db.Tbliletisim.Add(t);
            db.SaveChanges();
            return PartialView();
        }
    }
}