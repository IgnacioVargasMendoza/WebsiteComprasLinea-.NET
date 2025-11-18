using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Inventario.RegistrarRepuestos
{
    public interface IRegistrarRepuestoDAO
    {
        Task<int> Registrar(InventarioDto inventarioAGuardar);
    }
}
