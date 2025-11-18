using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Inventario
{
    public class InventarioDto
    {
        public int id { get; set; }

        [Display(Name = "Codigo del Repuesto")]
        [MinLength(4, ErrorMessage = "El codigo del repuesto debe tener al menos 4 caracteres.")]
        [Required]
        public string codigoDelRepuesto { get; set; }

        [Display(Name = "Nombre del Repuesto")]
        public string nombreDelRepuesto { get; set; }
        [Display(Name = "Marca del Repuesto")]
        public string marcaDelRepuesto { get; set; }
        [Display(Name = "Vehiculo")]
        public string vehiculo { get; set; }

        [Display(Name = "Modelo")]
        public string modelo { get; set; }
        [Display(Name = "Año")]
        public int anio { get; set; }

        [Display(Name = "Cantidad")]
        public int cantidad { get; set; }
        [Display(Name = "Fecha de Registro")]
        public DateTime fechaDeRegistro { get; set; }
        [Display(Name = "Fecha de Modificación")]
        public DateTime? fechaDeModificacion { get; set; }
        [Display(Name = "Estado")]
        public bool estado { get; set; }
        //public byte[] adjunto { get; set; }

    }
}

