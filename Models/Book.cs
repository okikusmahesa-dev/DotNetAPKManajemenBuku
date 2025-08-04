using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Judul wajib diisi.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Penulis wajib diisi.")]
        public string Author { get; set; }

        [Required(ErrorMessage = "ISBN wajib diisi.")]
        public string ISBN { get; set; }

        [Range(1, 9999, ErrorMessage = "Tahun terbit tidak valid.")]
        public int PublicationYear { get; set; }

        [Required(ErrorMessage = "Genre wajib diisi.")]
        public string Genre { get; set; }
    }
}
