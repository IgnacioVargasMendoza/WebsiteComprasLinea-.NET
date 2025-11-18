using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Inventario.ObtenerRepuestoPorId
{
    public interface IObtenerRepuestoPorIdLN
    {
        InventarioDto Obtener(int id);
    }
}
