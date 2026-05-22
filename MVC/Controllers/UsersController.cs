using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using MVC;

namespace MyApp.Namespace
{
    public class UsersController : Controller
    {
        ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult Index()
        {
            var users = _context.Users.ToList();

            return View("Index", users);
        }

        public IActionResult Create()
        {
            return View("Create");
        }

        public IActionResult Store(User request)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Add(request);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View("Create", request);
        }

        public IActionResult Edit(int id) 
        {
            var user = _context.Users.Find(id);
            return View("Edit", user);
        }

        public IActionResult Update(User request, int id) 
        {
            if (ModelState.IsValid)
            {
                request.Id = id;
                _context.Users.Update(request);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View("Edit", request);
        }

        public IActionResult Delete(int id) 
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
