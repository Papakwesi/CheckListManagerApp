using CheckListManagerApp.Models;
using CheckListManagerApp.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CheckListManagerApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;


        public HomeController(ILogger<HomeController> logger, ApplicationDbContext db, UserManager<ApplicationUser> userManager, IEmailService emailService)
        {
            _logger = logger;
            _db = db;
            _userManager = userManager;
            _emailService = emailService;
        }

        public IActionResult Index()
        {
            IEnumerable<Checklist> checklists = _db.Checklists.ToList();

            return View(checklists);
        }

        public IActionResult Create()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Create(Checklist checklist)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user != null)
            {
                checklist.CreatedByUserId = user.Id;
                ModelState.Remove(nameof(Checklist.CreatedByUserId)); 
            }

            if (ModelState.IsValid)
            {
                await _db.Checklists.AddAsync(checklist);
                await _db.SaveChangesAsync();

                if (user != null)
                {
                    string customerEmail = user.Email;
                    string subject = "Checklist Created - CheckListManagerApp";
                    string body = $@"
                        <h3>Thank you, {user.Name}!</h3>
                        <p>Your checklist <strong>{checklist.Title}</strong> has been successfully created.</p>
                        <p>Description: {checklist.Description}</p>
                        <p>Created on: {checklist.CreatedDate.ToShortDateString()}</p>
                        <p>— The CheckListManagerApp Team</p>
                    ";

                    await _emailService.SendEmailAsync(customerEmail, subject, body);
                }

                return RedirectToAction(nameof(Index));
            }

            return View(checklist);
        }


        [Authorize]
        public IActionResult Edit(int id)
        {
            var checklist = _db.Checklists.FirstOrDefault(u => u.Id == id);
            if(checklist == null)
            {
                return NotFound();
            }

            return View(checklist);
        }

        [Authorize]
        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public IActionResult Edit(Checklist checklist)
        {
            if (ModelState.IsValid)
            {
                _db.Checklists.Update(checklist);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(checklist);
        }

        [Authorize]
        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public IActionResult Remove(int id)
        {
            var checklist = _db.Checklists.FirstOrDefault(u => u.Id == id);

            if (checklist == null)
            {
                return NotFound();
            }

            _db.Checklists.Remove(checklist);
            _db.SaveChanges();

            return RedirectToAction(nameof(Index));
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
