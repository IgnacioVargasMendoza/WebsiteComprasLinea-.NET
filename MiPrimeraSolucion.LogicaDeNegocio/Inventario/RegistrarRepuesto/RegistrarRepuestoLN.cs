using MiPrimeraSolucion.AccesoADatos.Inventario.Registrar;
using MiPrimeraSolucion.LogicaDeNegocio.Comunes.GestorDeFechas;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Inventario.RegistrarRepuestos;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Comunes;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Inventario.RegistrarRepuesto;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Inventario.RegistrarRepuesto
{
    public class RegistrarRepuestoLN : IRegistrarRepuestoLN
    {
        private IRegistrarRepuestoDAO _registrarRepuestoDAO;
        private IFechaLN _fechaLN;

        public RegistrarRepuestoLN()
        {
            _registrarRepuestoDAO = new RegistrarRepuestoDAO();
            _fechaLN = new FechaLN();
        }

        public async Task<int> Registrar(InventarioDto inventarioARegistrar) { 
            inventarioARegistrar.fechaDeRegistro = _fechaLN.ObtenerFechaActual();
            inventarioARegistrar.fechaDeModificacion = null;
            inventarioARegistrar.estado = true;
            int cantidadFilasAfectadas = await _registrarRepuestoDAO.Registrar(inventarioARegistrar);
            return cantidadFilasAfectadas;
        }

    }
}
