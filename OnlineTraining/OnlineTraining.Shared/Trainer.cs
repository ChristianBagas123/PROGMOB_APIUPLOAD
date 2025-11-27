using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineTraining.Shared
{
    public class Trainer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nama trainer wajib diisi")]
        [StringLength(100, ErrorMessage = "Nama terlalu panjang")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Keahlian wajib diisi")]
        public string Expertise { get; set; } = string.Empty; // Misal: "Blazor", ".NET"

        [Required(ErrorMessage = "Bio wajib diisi")]
        public string Bio { get; set; } = string.Empty;
    }
}
