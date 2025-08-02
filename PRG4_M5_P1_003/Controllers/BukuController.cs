using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PRG4_M5_P1_003.Models;

namespace PRG4_M5_P1_003.Controllers
{
    public class BukuController : Controller
    {
        // pemanggilan repository buku
        private readonly Buku _bukuRepository;

        // konstruktor kelas yg akan kita gunakan untuk mengsetup repository buku
        public BukuController(IConfiguration configuration)
        {
            _bukuRepository = new Buku(configuration);
        }
        public IActionResult Index()
        {
            AnggotaModel anggotaModel = new AnggotaModel();

            string serializedModel = HttpContext.Session.GetString("Identity");

            if (serializedModel == null)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                anggotaModel = JsonConvert.DeserializeObject<AnggotaModel>(serializedModel);
            }

            if (anggotaModel.peran == "Anggota")
            {
                return RedirectToAction("Index", "Home");
            }

            // Jika peran bukan "Anggota", lanjutkan ke halaman kelola buku
            return View(_bukuRepository.getAllData());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(BukuModel BukuModel)
        {
            if(ModelState.IsValid)
            {
                _bukuRepository.insertData(BukuModel);
                TempData["SuccessMessage"] = "Data berhasil ditambahkan";
                return RedirectToAction("Index");
            }
            return View(BukuModel);
        }

        [HttpPost]
        public IActionResult Delete (int id)
        {
            var response = new { success = false, message = "Gagal menghapus BukuModel." };

            try
            {
                if (id != null)
                {
                    _bukuRepository.deleteData(id);
                    response = new { success = true, message = "BukuModel berhasil dihapus." };
                }
                else
                {
                    response = new { success = false, message = "BukuModel tidak ditemukan." };
                }
            }
            catch (Exception ex)
            {
                response = new { success = false, message = ex.Message };
            }

            return Json(response);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            BukuModel BukuModel = _bukuRepository.getData(id);
            if(BukuModel == null)
            {
                return NotFound();
            }
            return View(BukuModel);
        }
        [HttpPost]
        public IActionResult Edit(BukuModel BukuModel)
        {
            if (ModelState.IsValid)
            {
                BukuModel newBukuModel = _bukuRepository.getData(BukuModel.id);
                if(newBukuModel == null)
                {
                    return NotFound();
                }
                newBukuModel.judul = BukuModel.judul;
                newBukuModel.penulis = BukuModel.penulis;
                newBukuModel.penerbit = BukuModel.penerbit;
                newBukuModel.issn = BukuModel.issn;
                newBukuModel.tahun = BukuModel.tahun;
                _bukuRepository.updateData(newBukuModel);
                TempData["SuccessMessage"] = "BukuModel berhasil diupdate";
                return RedirectToAction("Index");
            }
            return View(BukuModel);
        }
    }
}
