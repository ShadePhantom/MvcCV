using MvcCV.Models.Entity;
using MvcCV.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcCV.Controllers
{
    public class SosyalMedyaController : Controller
    {
        // GET: SosyalMedya
        GenericRepository<TblSosyalMedya>repo = new GenericRepository<TblSosyalMedya>();
        public ActionResult Index()
        {
            var sosyalMedya = repo.List();
            return View(sosyalMedya);
        }
        [HttpGet]
        public ActionResult Ekle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Ekle(TblSosyalMedya p)
        {
            repo.TAdd(p);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult HesapGetir(int id) { 
           
            var hesap = repo.Find(x => x.ID == id);
            return View(hesap);
          
        }
        [HttpPost]
        public ActionResult HesapGetir(TblSosyalMedya p)
        {
            var hesap = repo.Find(x => x.ID == p.ID);
            hesap.Ad = p.Ad;
            hesap.Link = p.Link;
            hesap.ikon = p.ikon;
            repo.TUpdate(hesap);
            return RedirectToAction("Index");
        }
        public ActionResult Sil(int id)
        {
            var hesap= repo.Find(x => x.ID == id);
            if(hesap.Durum == true)
            {
                hesap.Durum = false;
            }
            else
            {
                hesap.Durum = true;
            }
            repo.TUpdate(hesap);
            return RedirectToAction("Index");

        }
    }
}