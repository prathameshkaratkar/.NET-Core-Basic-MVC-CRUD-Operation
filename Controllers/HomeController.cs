using CRUD_Operation.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CRUD_Operation.Controllers
{
    public class HomeController : Controller
    {

        CompanyContext db = new CompanyContext();
        public IActionResult Index()
        {
            return View(db.Students.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult CreateAfter(Student student)
        {
            db.Students.Add(student);
            db.SaveChanges();
            return Redirect("/Home/Index");
        }

        public IActionResult Edit(int Id)
        {
            Student student = db.Students.Find(Id);
            return View("Edit",student);
        }

        public IActionResult EditAfter(Student student)
        {
            Student studentToBeEdited = db.Students.Find(student.Id);
            studentToBeEdited.Name = student.Name;
            studentToBeEdited.Email = student.Email;
            studentToBeEdited.Address = student.Address;

            db.SaveChanges();
            return Redirect("/Home/Index");
        }

        public IActionResult Delete(int? Id)
        {
            Student student = db.Students.Find(Id);
            db.Students.Remove(student);
            db.SaveChanges();
            return Redirect("/Home/Index");
            
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
