using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MyOwnCRUD.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            var listofData = _context.Employees.ToList();
            return View();
        }


        [HttpGet]
        public ActionResult Create() { 
         
            return View();
        }

        [HttpPost]
        public ActionResult create(Employee model)
        {
            var model = new Employee();
        }
      
    }
}