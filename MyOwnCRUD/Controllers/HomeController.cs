using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MyOwnCRUD.Controllers
{
    public class HomeController : Controller
    {
        MyOwnCRUDDBContext _context = new MyOwnCRUDDBContext();
        public ActionResult Index()
        {
            var listofData = _context.Employees.ToList();
            return View(listofData);
        }


        [HttpGet]
        public ActionResult Create() { 
         
            return View();
        }

        [HttpPost]
        public ActionResult Create(Employee model)
        {
            _context.Employees.Add(model);
            _context.SaveChanges();
            ViewBag.Message = "Data Saved Successfully";
            return View();   
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var data = _context.Employees.Where(x => x.Id == id).FirstOrDefault();
            return View(data);
        }

        [HttpPost]
        
        public ActionResult Edit(Employee Model)
            var data = _context.Employees.Where(x => x.Id == id).FirstOrDefault();
            if(data != null)
            {
            data.Employee_Name = Model.Employee_Name;
            _context.SaveChanges();
             }
    return RedirectToAction("Index");

    }
}