using System.ComponentModel.DataAnnotations;

namespace PRG4_M5_P1_003.Models
{
    public class AnggotaModel
    {
        public int id { get; set; }

        [Required(ErrorMessage = "nama wajib di isi")]
        [MaxLength(30, ErrorMessage = "nama maksimal 30 karakter")]
        public string username { get; set; }
        public string password { get; set; }
        public string nama { get; set; }

        [Required(ErrorMessage = "umur wajib diisi")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "Format Umur tidak valid. Gunakan format XX")]

        public int umur { get; set; }

        [Required(ErrorMessage = "alamat wajib di isi")]
        [MaxLength(30, ErrorMessage = "alamat maksimal 30 karakter")]
        [RegularExpression("^[a-zA-Z ]*$", ErrorMessage = "alamat hanya boleh berisi huruf")]

        public string alamat { get; set; }

        [Required(ErrorMessage = "nomer hp wajib diisi")]
        [MaxLength(12, ErrorMessage = "nomor hp maksimal 12 karakter")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "Format nomer hp tidak valid.")]

        public string nomor_hp { get; set; }
        public string peran { get; set; }

    }
}
