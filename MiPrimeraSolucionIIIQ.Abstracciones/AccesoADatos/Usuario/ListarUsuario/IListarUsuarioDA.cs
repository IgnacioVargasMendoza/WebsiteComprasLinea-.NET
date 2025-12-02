using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Clientes;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Usuario.ListarUsuario
{
    public interface IListarUsuarioDA
    {
        List<UsuarioDto> Obtener();
    }
}
