using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Cliente.EditarCliente
{
    public interface IEditarClienteLN
    {
        Task<int> EditarCliente(ClienteDto clienteAEditar);
    }
}
