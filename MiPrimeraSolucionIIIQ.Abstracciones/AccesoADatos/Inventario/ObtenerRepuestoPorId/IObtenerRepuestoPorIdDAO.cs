using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Inventario.ObtenerRepuestoPorId
{
    public interface IObtenerRepuestoPorIdDAO
    {
        InventarioDto Obtener(int idDelRepuesto);
    }
}
