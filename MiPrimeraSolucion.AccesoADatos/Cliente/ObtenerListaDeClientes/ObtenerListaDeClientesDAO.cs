using MiPrimeraSolucion.AccesoADatos.Entidades;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Cliente.ObtenerListaDeClientes;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Cliente.ObtenerListaDeClientes
{
    public class ObtenerListaDeClientesDAO : IObtenerListaDeClientesDAO
    {
        private Contexto _contexto;

        public ObtenerListaDeClientesDAO()
        {
            _contexto = new Contexto();
        }

        public List<ClienteDto> Obtener()
        {
            List<ClienteDto> listaDeClientes = (from cliente in _contexto.Clientes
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
                                                }).ToList();


            return listaDeClientes;
        }

    }
}
