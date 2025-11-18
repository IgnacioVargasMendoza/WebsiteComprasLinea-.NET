using MiPrimeraSolucion.AccesoADatos.Cliente.RegistrarCliente;
using MiPrimeraSolucion.LogicaDeNegocio.Comunes.GestorDeFechas;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Cliente.RegistrarCliente;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Cliente.RegistrarCliente;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Comunes;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Cliente.RegistrarCliente
{
    public class RegistrarClienteLN : IRegistrarClienteLN
    {
        private IRegistrarClienteDAO _registrarClienteDAO;
        private IFechaLN _fechaLN;
        public RegistrarClienteLN()
        {
            _registrarClienteDAO = new RegistrarClienteDAO();
            _fechaLN = new FechaLN();
        }

        public async Task<int> RegistrarCliente(ClienteDto clienteAGuardar)
        {
            clienteAGuardar.FechaDeRegistro = _fechaLN.ObtenerFechaActual();
            clienteAGuardar.FechaDeModificacion = null;
            clienteAGuardar.Estado = true;
            int cantidadFilasAfectadas = await _registrarClienteDAO.RegistrarCliente(clienteAGuardar);
            return cantidadFilasAfectadas;
        }
    }
}
