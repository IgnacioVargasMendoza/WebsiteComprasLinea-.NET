using MiPrimeraSolucion.AccesoADatos.Entidades;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Cliente.ObtenerClientePorId;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Clientes;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Cliente.ObtenerClientePorId
{
    public class ObtenerClientePorIdDAO : IObtenerClientePorIdDAO
    {
        private Contexto _contexto;
        public ObtenerClientePorIdDAO()
        {
            _contexto = new Contexto();
        }

        public ClienteDto ObtenerClientePorId(int identificacionCliente)
        {
            ClienteDto clienteEnBaseDatos = (from cliente in _contexto.Clientes
                                             where cliente.Identificacion == identificacionCliente
                                             select new ClienteDto { 
                                                    Identificacion = cliente.Identificacion,
                                                    Nombre = cliente.Nombre,
                                                    PrimerApellido = cliente.PrimerApellido,
                                                    SegundoApellido = cliente.SegundoApellido,
                                                    Telefono = cliente.Telefono,
                                                    Correo = cliente.Correo,
                                                    FechaDeRegistro = cliente.FechaDeRegistro,
                                                    FechaDeModificacion = cliente.FechaDeModificacion,
                                                    Estado = cliente.Estado
                                             }).FirstOrDefault();
            return clienteEnBaseDatos;
        }
    }
}
