using MiPrimeraSolucion.AccesoADatos.Cliente.ObtenerListaDeClientes;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Cliente.ObtenerListaDeClientes;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Cliente.ObtenerListaDeClientes;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Cliente.ObtenerListaDeClientes
{
    public class ObtenerListaDeClientesLN : IObtenerListaDeClientesLN
    {
        private readonly IObtenerListaDeClientesDAO _obtenerListaDeClientesDAO;
        public ObtenerListaDeClientesLN()
        {
            _obtenerListaDeClientesDAO = new ObtenerListaDeClientesDAO();
        }

        public List<ClienteDto> Obtener()
        {
            List<ClienteDto> listaDeClientes = _obtenerListaDeClientesDAO.Obtener();
            return listaDeClientes;
        }

    }
}
