using MiPrimeraSolucion.AccesoADatos.Entidades;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Inventario.EliminarRepuesto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Inventario.EliminarRepuesto
{
    public class EliminarRepuestoDAO : IEliminarRepuestoDAO
    {
        private Contexto _elContexto;

        public EliminarRepuestoDAO()
        {
            _elContexto = new Contexto();
        }
        public int Eliminar(int idDelRepuestoAEliminar)
        {
            InventarioDAO elRepuestoAEliminar = _elContexto.Inventarios.FirstOrDefault(repuesto => repuesto.id == idDelRepuestoAEliminar);
            if (elRepuestoAEliminar == null)
            {
                return 0;
            }
            _elContexto.Inventarios.Remove(elRepuestoAEliminar);
            int cantidadDeFilasAfectadas = _elContexto.SaveChanges();
            return cantidadDeFilasAfectadas;
        }

    }
}
