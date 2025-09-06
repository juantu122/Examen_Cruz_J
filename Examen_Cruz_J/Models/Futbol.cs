using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_Cruz_J.Models
{
    public class Futbol
    {
        public Futbol( string nombre, string alimentacion, int edad, string ciudadania, decimal peso, string genero, string paisOrigen, string liga, int partidosJugados)
        {
          
            Nombre = nombre;
            Alimentacion = alimentacion;
            Edad = edad;
            Ciudadania = ciudadania;
            
            Peso = peso;
            Genero = genero;
            PaisOrigen = paisOrigen;
            Liga = liga;
            PartidosJugados = partidosJugados;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ID")]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        [Column("NOMBRE")]

        public string Nombre { get; set; }
        [Required]
        [MaxLength(100)]
        [Column("ALIMENTACION")]
        public string Alimentacion { get; set; }
        [Required]
        [Column("EDAD")]
        public int Edad { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("CIUDADANIA")]
        public string Ciudadania { get; set; }
        [Required]
        [Column("FECHA_REGISTRO")]

        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        [Required]
        [Column("PESO", TypeName = "decimal(10,2)")]
        public decimal Peso { get; set; }
        [Required]
        [MaxLength(100)]
        [Column("GENERO")]
        public string Genero { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("lUGAR DE NACIMIENTO")]
        public string PaisOrigen { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("Liga")]
        public string Liga { get; set; }
        [Required]
        [Column("Partidos Jugados")]
        public int PartidosJugados { get; set; }



    }
}
