using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PRG4_M5_P1_003.Models;
using System.Diagnostics;

namespace PRG4_M5_P1_003.Controllers
{
    public class HomeController : Controller
    {
        //private readonly ILogger<HomeController> _logger;

        private readonly Anggota _anggotaRepository;

        public HomeController(IConfiguration configuration)
        {
            _anggotaRepository = new Anggota(configuration);
        }


        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            AnggotaModel anggotaModel = _anggotaRepository.getDataByUsername_Password(username, password);

            //validasi pengguna
/*            Console.WriteLine(anggotaModel.peran);
            if (anggotaModel.id == 0)
            {
                TempData["ErrorMessage"] = "Username atau password salah!";

                return RedirectToAction("Index", "Home");
            }
            else if (anggotaModel.peran == "Anggota")
            {
                TempData["ErrorMessage"] = "Anggota dilarang masuk!";

                return RedirectToAction("Index", "Home");
            }*/

            //mengkonversi model menjadi data json
            string serializedModel = JsonConvert.SerializeObject(anggotaModel);

            //membuat sesi berdasarkan key-value berikut
            HttpContext.Session.SetString("Identity", serializedModel);
            return RedirectToAction("Index", "Buku");
        }

        public IActionResult Privacy()
        {
            return View();
        }

    }
}