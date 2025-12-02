using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Usuario.ListarUsuario;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Usuario.ListarUsuario
{
    public class ListarUsuarioDA : IListarUsuarioDA
    {
        private Contexto _contexto;

        public ListarUsuarioDA()
        {
            _contexto = new Contexto();
        }
        public List<UsuarioDto> Obtener()
        {
            List<UsuarioDto> listaDeUsuarios = (from usuario in _contexto.Usuarios
                                                select new UsuarioDto
                                                {
                                                    IdUsuario = usuario.IdUsuario,
                                                    Nombre = usuario.Nombre,
                                                    Apellido1 = usuario.Apellido1,
                                                    Apellido2 = usuario.Apellido2,
                                                    Email = usuario.Email,
                                                }).ToList();

            return listaDeUsuarios;
        }
    }
}
