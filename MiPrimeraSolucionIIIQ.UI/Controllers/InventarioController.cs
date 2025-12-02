using MiPrimeraSolucion.LogicaDeNegocio.Inventario.EditarRepuesto;
using MiPrimeraSolucion.LogicaDeNegocio.Inventario.ListaDeRepuestos;
using MiPrimeraSolucion.LogicaDeNegocio.Inventario.ObtenerRepuestoPorId;
using MiPrimeraSolucion.LogicaDeNegocio.Inventario.RegistrarRepuesto;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Inventario.EditarRepuesto;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Inventario.ObtenerListaDeRepuestos;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Inventario.ObtenerRepuestoPorId;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Inventario.RegistrarRepuesto;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace MiPrimeraSolucionIIIQ.UI.Controllers
{
    public class InventarioController : Controller
    {
        private readonly IObtenerListaDeRepuestosLN _obtenerListaDeRepuestosLN;
        private readonly IRegistrarRepuestoLN _registrarRepuestoLN;
        private readonly IEditarRepuestoLN _editarRepuestoLN;
        private readonly IObtenerRepuestoPorIdLN _obtenerRepuestoPorIdLN;

        public InventarioController()
        {
            _obtenerListaDeRepuestosLN = new ObtenerListaDeRepuestosLN();
            _registrarRepuestoLN = new RegistrarRepuestoLN();
            _editarRepuestoLN = new EditarRepuestoLN();
            _obtenerRepuestoPorIdLN = new ObtenerRepuestoPorIdLN();
        }

        // GET: Inventario
        public ActionResult listarInventario()
        {
            List<InventarioDto> listaDeRepuestos = _obtenerListaDeRepuestosLN.Obtener();
            return View(listaDeRepuestos);
        }

        // GET: Inventario/Details/5
        public ActionResult detallesInventario(int id)
        {
            InventarioDto inventario = _obtenerRepuestoPorIdLN.Obtener(id);
            return View(inventario);
        }

        // GET: Inventario/Create
        public ActionResult agregarInventario()
        {
            return View();
        }

        // POST: Inventario/Create
        [HttpPost]
        public async Task<ActionResult> agregarInventario(InventarioDto inventarioARegistrar)
        {
            try
            {
                int cantidadDatosInsertados = await _registrarRepuestoLN.Registrar(inventarioARegistrar);

                return RedirectToAction("listarInventario");
            }
            catch
            {
                return View();
            }
        }

        // GET: Inventario/Edit/5
        public ActionResult editarInventario(int id)
        {
            InventarioDto inventario = _obtenerRepuestoPorIdLN.Obtener(id);
            return View(inventario);
        }

        // POST: Inventario/Edit/5
        [HttpPost]
        public ActionResult editarInventario(int id, InventarioDto inventarioAEditar)
        {
            try
            {
                int cantidadDatosActualizados = _editarRepuestoLN.Editar(inventarioAEditar);

                return RedirectToAction("listarInventario");
            }
            catch (Exception e)
            {
                ViewBag.mensaje = e;
                return View();
            }
        }

        // GET: Inventario/Delete/5
        public ActionResult eliminarInventario(int id)
        {
            InventarioDto inventario = _obtenerRepuestoPorIdLN.Obtener(id);
            return View(inventario);
        }

        // POST: Inventario/Delete/5
        [HttpPost]
        public ActionResult eliminarInventario(int id, InventarioDto inventarioAEliminar)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("listarInventario");
            }
            catch
            {
                return View();
            }
        }
    }
}
