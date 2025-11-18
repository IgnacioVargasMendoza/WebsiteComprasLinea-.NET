using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Inventario.ObtenerListaDeRepuestos
{
    public interface IObtenerListaDeRepuestosLN
    {
        List<InventarioDto> Obtener();
    }
}
