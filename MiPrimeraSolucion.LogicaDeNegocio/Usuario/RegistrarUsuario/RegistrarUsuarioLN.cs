using MiPrimeraSolucion.AccesoADatos.Usuario.RegistrarUsuario;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Usuario.RegistrarUsuario;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Usuario.RegistrarUsuario;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Usuario.RegistrarUsuario
{
    public class RegistrarUsuarioLN : IRegistrarUsuarioLN
    {
        private IRegistrarUsuarioDA _registrarUsuarioDA;

        public RegistrarUsuarioLN()
        {
            _registrarUsuarioDA = new RegistrarUsuarioDA();
        }

        public async Task<int> Guardar(UsuarioDto usuarioAGuardar)
        {
           int cantidadRegistrosAfectados = await _registrarUsuarioDA.Registrar(usuarioAGuardar);
            return cantidadRegistrosAfectados;
        }
    }
}
