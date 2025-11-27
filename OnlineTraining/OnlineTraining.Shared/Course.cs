using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineTraining.Shared
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Judul kelas wajib diisi")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Deskripsi wajib diisi")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kategori wajib diisi")]
        public string Category { get; set; } = string.Empty; // Misal: "Programming"

        [Range(1, int.MaxValue, ErrorMessage = "Trainer harus dipilih")]
        public int TrainerId { get; set; }

        // Properti ini tidak disimpan di DB, hanya untuk tampilan
        // Akan diisi oleh API
        public string TrainerName { get; set; } = string.Empty;

        public string? ImagePath { get; set; }
    }
}
