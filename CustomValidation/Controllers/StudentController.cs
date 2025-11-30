using CustomValidation.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CustomValidation.Controllers
{
    public class StudentController : Controller
    {
        static List<Student> students = new List<Student>();
        public ActionResult Index()
        {
            return View(students);
        }

        [HttpGet]

        public ActionResult Create()
        {
            return View(new Student());
        }

        [HttpPost]

        public ActionResult Create(Student stu)
        {
            if(ModelState.IsValid)
            {
                students.Add(stu);
                TempData["msg"] = "student added succssfully";
                return RedirectToAction("Index");

            }
            return View(stu);
        }

        public ActionResult Search(string id)
        {
            var data = (from s in students where s.Name.Contains(id) select s).ToList();
            return View(data);

        }
    }
}