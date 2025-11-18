using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Cliente.RegistrarCliente
{
    public interface IRegistrarClienteLN
    {
        Task<int> RegistrarCliente(ClienteDto clienteAGuardar);
    }
}
