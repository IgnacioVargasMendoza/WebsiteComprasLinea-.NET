using MiPrimeraSolucion.AccesoADatos.Entidades;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Cliente.RegistrarCliente;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Clientes;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Cliente.RegistrarCliente
{
    public class RegistrarClienteDAO : IRegistrarClienteDAO
    {
        private Contexto _contexto;
        public RegistrarClienteDAO()
        {
            _contexto = new Contexto();
        }

        public async Task<int> RegistrarCliente(ClienteDto clienteAGuardar) { 
            ClienteDAO clienteConvertidoEnDAO = ConvertirObjetoEntidad(clienteAGuardar);
            _contexto.Clientes.Add(clienteConvertidoEnDAO);
            int cantidadFilasAfectadas = await _contexto.SaveChangesAsync();
            return cantidadFilasAfectadas;

        }

        private ClienteDAO ConvertirObjetoEntidad(ClienteDto clienteAConvertir)
        {
            return new ClienteDAO
            {
                Identificacion = clienteAConvertir.Identificacion,
                Nombre = clienteAConvertir.Nombre,
                PrimerApellido = clienteAConvertir.PrimerApellido,
                SegundoApellido = clienteAConvertir.SegundoApellido,
                Telefono = clienteAConvertir.Telefono,
                Correo = clienteAConvertir.Correo,
                FechaDeRegistro = clienteAConvertir.FechaDeRegistro,
                FechaDeModificacion = clienteAConvertir.FechaDeModificacion,
                Estado = clienteAConvertir.Estado
            };
        }
    }
}
