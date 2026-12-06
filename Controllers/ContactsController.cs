using Microsoft.AspNetCore.Mvc;
using ProjeAdi.Services;
using ProjeAdi.Models;

namespace ProjeAdi.Controllers
{
    public class ContactsController : Controller
    {

        private readonly IContactRepository _repo;
        private readonly ILogger<ContactsController> _logger;

        public ContactsController(IContactRepository repo, ILogger<ContactsController> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var items = _repo.GetAll();
            return View(items.ToList());
        }

        public IActionResult Details(int id)

        {
            var contact = _repo.GetById(id);
            if (contact == null)
            {
                _logger.LogWarning($"Contact with ID {id} not found.");
                return NotFound();
            }
            ViewData["Title"] = $"Kisi guncelle";
            return View(contact);
        }


        private IActionResult NotFoundView()
        {
            Response.StatusCode = 404;
            ViewData["Title"] = "Kisi bulunamadi";
            ViewBag.Message = "Aradiginiz kisi bulunamadi.";
            return View("NotFound"); // veya return NotFound();
        }

        [HttpGet("create")]
        public IActionResult Create()
        {
            ViewData["Title"] = "Yeni Kisi";
            return View(new Contact());
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Contact contact)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Yeni Kisi";
                return View(contact);
            }
            _repo.Add(contact);
            _logger.LogInformation($"Kisi Eklendi: {contact.Id} {contact.FirstName} {contact.LastName}");
            TempData["Success"] = "Kayit eklendi";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("edit/{id}")]
        public IActionResult Edit(int id)
        {
            var contact = _repo.GetById(id);
            if (contact == null)
                return NotFoundView();

            ViewData["Title"] = "Kisi Goruntuleme";
            return View(contact);
        }

        [HttpPost("edit/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Contact contact)
        {
            if (id != contact.Id)
            {
                ModelState.AddModelError(string.Empty, "Gecersiz istek!");
            }
            if (ModelState.IsValid)
            {
                ViewData["Title"] = "Kisi Guncelle";
                return View(contact);
            }
            var ok = _repo.Update(contact);
            if (!ok)
                return NotFoundView();
            _logger.LogInformation($"Kisi Guncellendi: {contact.Id} {contact.FirstName} {contact.LastName}");
            TempData["Success"] = "Kayit guncellendi";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var contact = _repo.GetById(id);
            if (contact is null)
                return NotFoundView();
            ViewData["Title"] = "Silme Onayı";
            return View(contact);
        }

        [HttpPost("delete/{id}")]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var ok = _repo.Delete(id);
            if (!ok)
                return NotFoundView();
            TempData["Success"] = "Kayit silindi";
            return RedirectToAction(nameof(Index));    
        }

    }
}