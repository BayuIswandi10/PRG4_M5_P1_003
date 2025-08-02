using Microsoft.AspNetCore.Mvc;
using PRG4_M5_P1_003.Models;


namespace PRG4_M5_P1_003.Controllers
{
    public class AnggotaController : Controller
    {

        public readonly Anggota _anggotaRepository;

        public AnggotaController(IConfiguration configuration)
        {
            _anggotaRepository = new Anggota(configuration);
        }

        public IActionResult Index()
        {

            return View(_anggotaRepository.getAllData());
        }

        [HttpGet]

        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]

        public IActionResult Create(AnggotaModel AnggotaModel)
        {
            if (ModelState.IsValid)
            {
                _anggotaRepository.insertData(AnggotaModel);
                TempData["SuccessMessage"] = "Data berhasil ditambahkan";
                return RedirectToAction("Index");
            }

            return View(AnggotaModel);
        }


        [HttpPost]

        public IActionResult Delete(int id)
        {
            var response = new { success = false, message = "Gagal menghapus BukuModel." };

            try
            {
                if (id != null)
                {
                    _anggotaRepository.deleteData(id);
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
            AnggotaModel AnggotaModel = _anggotaRepository.getData(id);

            if (AnggotaModel == null)
            {
                return NotFound();
            }

            return View(AnggotaModel);
        }


        [HttpPost]

        public IActionResult Edit(AnggotaModel AnggotaModel)
        {
            if (ModelState.IsValid)
            {
                AnggotaModel newAnggotaModel = _anggotaRepository.getData(AnggotaModel.id);

                if (newAnggotaModel == null)
                {
                    return NotFound();
                }

                newAnggotaModel.username = AnggotaModel.username;
                newAnggotaModel.password = AnggotaModel.password;
                newAnggotaModel.nama = AnggotaModel.nama;
                newAnggotaModel.umur = AnggotaModel.umur;
                newAnggotaModel.alamat = AnggotaModel.alamat;
                newAnggotaModel.nomor_hp = AnggotaModel.nomor_hp;
                newAnggotaModel.peran = AnggotaModel.peran;

                _anggotaRepository.updateData(newAnggotaModel);
                TempData["SuccessMessage"] = "AnggotaModel berhasil diupdate.";
                return RedirectToAction("Index");

            }

            return View(AnggotaModel);
        }
    }
}
