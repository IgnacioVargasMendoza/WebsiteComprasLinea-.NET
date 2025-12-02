using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Usuario.RegistrarUsuario
{
    public interface IRegistrarUsuarioLN
    {
        Task<int> Guardar(UsuarioDto usuarioAGuardar);
    }
}
