using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Entidades
{   
    [Table("CLIENTES")]
    public class ClienteDAO
    {
        [Key]
        [Column("IDENTIFICACION")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Identificacion { get; set; }

        [Column("NOMBRE")]
        public string Nombre { get; set; }
        [Column("PRIMER_APELLIDO")]
        public string PrimerApellido { get; set; }
        [Column("SEGUNDO_APELLIDO")]
        public string SegundoApellido { get; set; }
        [Column("TELEFONO")]
        public string Telefono { get; set; }
        [Column("CORREO")]
        public string Correo { get; set; }
        [Column("FECHA_REGISTRO")]
        public DateTime FechaDeRegistro { get; set; }
        [Column("FECHA_MODIFICACION")]
        public DateTime? FechaDeModificacion { get; set; }
        [Column("ESTADO")]
        public bool Estado { get; set; }
    }
}
