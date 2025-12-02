using MiPrimeraSolucion.AccesoADatos.Entidades;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Usuario.RegistrarUsuario;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Usuario.RegistrarUsuario
{
    public class RegistrarUsuarioDA : IRegistrarUsuarioDA
    {
        private Contexto _contexto;

        public RegistrarUsuarioDA()
        {
            _contexto = new Contexto();
        }

        public async Task<int> Registrar(UsuarioDto usuarioAGuardar)
        {
            UsuarioDA usuarioConvertidoEnDA = ConvertirObjetoEntidad(usuarioAGuardar);
            _contexto.Usuarios.Add(usuarioConvertidoEnDA);
            int cantidadFilasAfectadas = await _contexto.SaveChangesAsync();
            return cantidadFilasAfectadas;
        }

        private UsuarioDA ConvertirObjetoEntidad(UsuarioDto usuarioAGuardar)
        {
            return new UsuarioDA
            {
                IdUsuario = usuarioAGuardar.IdUsuario,
                Nombre = usuarioAGuardar.Nombre,
                Apellido1 = usuarioAGuardar.Apellido1,
                Apellido2 = usuarioAGuardar.Apellido2,
                Email = usuarioAGuardar.Email
            };
        }
    }
}
