using MiPrimeraSolucion.AccesoADatos.Inventario.EditarRepuesto;
using MiPrimeraSolucion.LogicaDeNegocio.Comunes.GestorDeFechas;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Inventario.EditarRepuesto;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Comunes;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Inventario.EditarRepuesto;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Inventario.EditarRepuesto
{
    public class EditarRepuestoLN : IEditarRepuestoLN
    {
        private IEditarRepuestoDAO _editarRepuestoDAO;
        private IFechaLN _fechaLN;
        public EditarRepuestoLN()
        {
            _editarRepuestoDAO = new EditarRepuestoDAO();
            _fechaLN = new FechaLN();
        }

        public int Editar(InventarioDto inventarioAEditar) { 
            inventarioAEditar.fechaDeModificacion = _fechaLN.ObtenerFechaActual();
            int cantidadDeRegistrosAfectados = _editarRepuestoDAO.Editar(inventarioAEditar);
            return cantidadDeRegistrosAfectados;
        }

    }
}
