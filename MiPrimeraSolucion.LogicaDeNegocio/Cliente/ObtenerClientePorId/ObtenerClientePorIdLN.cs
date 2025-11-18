using MiPrimeraSolucion.AccesoADatos.Cliente.ObtenerClientePorId;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Cliente.ObtenerClientePorId;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Cliente.ObtenerClientePorId;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Cliente.ObtenerClientePorId
{
    public class ObtenerClientePorIdLN : IObtenerClientePorIdLN
    {
        private IObtenerClientePorIdDAO _obtenerClientePorIdDAO;

        public ObtenerClientePorIdLN()
        {
            _obtenerClientePorIdDAO = new ObtenerClientePorIdDAO();
        }

        public ClienteDto ObtenerClientePorId(int identificacionCliente)
        {
            return _obtenerClientePorIdDAO.ObtenerClientePorId(identificacionCliente);
        }
    }
}
