using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Usuario.ListarUsuario
{
    public interface IListarUsuarioLN
    {
        List<UsuarioDto> Ejecutar();
    }
}
