using MiPrimeraSolucion.AccesoADatos.Cliente.EditarCliente;
using MiPrimeraSolucion.LogicaDeNegocio.Comunes.GestorDeFechas;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Cliente.EditarCliente;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Cliente.EditarCliente;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Comunes;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Cliente.EditarCliente
{
    public class EditarClienteLN : IEditarClienteLN
    {
        private IEditarClienteDAO _editarClienteDAO;
        private IFechaLN _fechaLN;
        public EditarClienteLN()
        {
            _editarClienteDAO = new EditarClienteDAO();
            _fechaLN = new FechaLN();
        }

        public async Task<int> EditarCliente(ClienteDto clienteAEditar)
        {
            clienteAEditar.FechaDeModificacion = _fechaLN.ObtenerFechaActual();
            int cantidadDeRegistrosAfectados = await _editarClienteDAO.EditarCliente(clienteAEditar);
            return cantidadDeRegistrosAfectados;
        }
    }
}
