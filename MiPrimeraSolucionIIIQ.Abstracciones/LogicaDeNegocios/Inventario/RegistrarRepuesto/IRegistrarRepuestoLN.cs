using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Inventario.RegistrarRepuesto
{
    public interface IRegistrarRepuestoLN
    {
        Task<int> Registrar(InventarioDto inventarioARegistrar);
    }
}
