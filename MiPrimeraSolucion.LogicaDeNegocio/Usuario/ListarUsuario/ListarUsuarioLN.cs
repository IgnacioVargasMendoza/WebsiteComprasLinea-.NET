using MiPrimeraSolucion.AccesoADatos.Usuario.ListarUsuario;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Usuario.ListarUsuario;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Usuario.ListarUsuario;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Usuario.ListarUsuario
{
    public class ListarUsuarioLN : IListarUsuarioLN
    {
        private readonly IListarUsuarioDA _listarUsuarioDA;
        public ListarUsuarioLN()
        {
            _listarUsuarioDA = new ListarUsuarioDA();
        }

        public List<UsuarioDto> Ejecutar()
        {
            return _listarUsuarioDA.Obtener();
        }
    }
}
