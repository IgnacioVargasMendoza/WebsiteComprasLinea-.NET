using MiPrimeraSolucion.AccesoADatos.Entidades;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Cliente.EditarCliente;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Cliente.EditarCliente
{
    public class EditarClienteDAO : IEditarClienteDAO
    {
        private Contexto _contexto;
        public EditarClienteDAO()
        {
            _contexto = new Contexto();
        }

        public async Task<int> EditarCliente(ClienteDto clienteAEditar)
        {
            ClienteDAO clienteExistente = _contexto.Clientes.FirstOrDefault(clienteABuscar => clienteABuscar.Identificacion == clienteAEditar.Identificacion);
            if (clienteExistente != null)
            {
                clienteExistente.Nombre = clienteAEditar.Nombre;
                clienteExistente.PrimerApellido = clienteAEditar.PrimerApellido;
                clienteExistente.SegundoApellido = clienteAEditar.SegundoApellido;
                clienteExistente.Telefono = clienteAEditar.Telefono;
                clienteExistente.Correo = clienteAEditar.Correo;
                clienteExistente.FechaDeModificacion = clienteAEditar.FechaDeModificacion;
                clienteExistente.Estado = clienteAEditar.Estado;
                int cantidadFilasAfectadas = await _contexto.SaveChangesAsync();
                return cantidadFilasAfectadas;
            }
            return 0; 
        }
    }
}
