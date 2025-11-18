using MiPrimeraSolucion.AccesoADatos.Inventario.ObtenerRepuestoPorId;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Inventario.ObtenerRepuestoPorId;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Inventario.ObtenerRepuestoPorId;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Inventario.ObtenerRepuestoPorId
{
    public class ObtenerRepuestoPorIdLN : IObtenerRepuestoPorIdLN
    {
        private IObtenerRepuestoPorIdDAO _obtenerRepuestoPorIdDAO;

        public ObtenerRepuestoPorIdLN()
        {
            _obtenerRepuestoPorIdDAO = new ObtenerRepuestoPorIdDAO();
        }

        public InventarioDto Obtener(int id)
        {
            return _obtenerRepuestoPorIdDAO.Obtener(id);
        }
    }
}
