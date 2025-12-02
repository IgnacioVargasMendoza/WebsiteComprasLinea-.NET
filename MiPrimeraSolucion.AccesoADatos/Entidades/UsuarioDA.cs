using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Linq.Mapping;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ColumnAttribute = System.ComponentModel.DataAnnotations.Schema.ColumnAttribute;
using TableAttribute = System.ComponentModel.DataAnnotations.Schema.TableAttribute;


namespace MiPrimeraSolucion.AccesoADatos.Entidades
{
    [Table("USUARIOS")]
    public class UsuarioDA
    {
        [Column("ID")]
        [Key]
        public int IdUsuario { get; set; }

        [Column("NOMBRE")]
        public string Nombre { get; set; }

        [Column("APELLIDO1")]
        public string Apellido1 { get; set; }

        [Column("APELLIDO2")]
        public string Apellido2 { get; set; }

        [Column("EMAIL")]
        public string Email { get; set; }
    }
}
