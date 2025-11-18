using MiPrimeraSolucion.AccesoADatos.Entidades;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Inventario.EditarRepuesto;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Inventario.EditarRepuesto
{
    public class EditarRepuestoDAO : IEditarRepuestoDAO
    {
        private Contexto _contexto;
        public EditarRepuestoDAO()
        { 
            _contexto = new Contexto();
        }

        public int Editar(InventarioDto inventarioAEditar) 
        {
            InventarioDAO elInventarioEnBaseDeDatos = _contexto.Inventarios.FirstOrDefault(inventarioABuscar => inventarioABuscar.id == inventarioAEditar.id);
            if (elInventarioEnBaseDeDatos == null)
            {
                return 0;
            }
            elInventarioEnBaseDeDatos.anio = inventarioAEditar.anio;
            elInventarioEnBaseDeDatos.cantidad = inventarioAEditar.cantidad;
            elInventarioEnBaseDeDatos.codigoDelRepuesto = inventarioAEditar.codigoDelRepuesto;
            elInventarioEnBaseDeDatos.estado = inventarioAEditar.estado;
            elInventarioEnBaseDeDatos.fechaDeModificacion = inventarioAEditar.fechaDeModificacion;
            elInventarioEnBaseDeDatos.modelo = inventarioAEditar.modelo;

            int cantidadDeFilasAfectadas = _contexto.SaveChanges();

            return cantidadDeFilasAfectadas;
        }

    }
}
