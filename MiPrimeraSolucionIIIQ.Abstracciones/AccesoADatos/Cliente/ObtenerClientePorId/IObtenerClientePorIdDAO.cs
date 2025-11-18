using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Cliente.ObtenerClientePorId
{
    public interface IObtenerClientePorIdDAO
    {
        ClienteDto ObtenerClientePorId(int identificacionCliente);
    }
}
