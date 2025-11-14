using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TPV_Gastronomico.Models
{
    public enum TipoComida { Almuerzo, Cena }

    public class Reserva
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime Fecha { get; set; } // fecha completa; en UI separar fecha/hora si quieres

        [Required]
        public TipoComida Tipo { get; set; }

        public int MesaId { get; set; }
        [ForeignKey("MesaId")]
        public Mesa Mesa { get; set; }

        public int UsuarioId { get; set; }
        [ForeignKey("UsuarioId")]
        public User Usuario { get; set; }

        public int NumPersonas { get; set; }
    }
}
