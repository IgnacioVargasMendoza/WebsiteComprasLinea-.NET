using MiPrimeraSolucion.LogicaDeNegocio.Cliente.EditarCliente;
using MiPrimeraSolucion.LogicaDeNegocio.Cliente.ObtenerClientePorId;
using MiPrimeraSolucion.LogicaDeNegocio.Cliente.ObtenerListaDeClientes;
using MiPrimeraSolucion.LogicaDeNegocio.Cliente.RegistrarCliente;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Cliente.ObtenerListaDeClientes;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Cliente.EditarCliente;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Cliente.ObtenerClientePorId;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Cliente.ObtenerListaDeClientes;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Cliente.RegistrarCliente;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace MiPrimeraSolucionIIIQ.UI.Controllers
{
    public class ClientesController : Controller
    {
        private readonly IRegistrarClienteLN _registrarClienteLN;
        private readonly IObtenerListaDeClientesLN _obtenerListaDeClientesLN;
        private readonly IObtenerClientePorIdLN _obtenerClientePorIdLN;
        private readonly IEditarClienteLN _editarClienteLN;

        public ClientesController()
        {
            _registrarClienteLN = new RegistrarClienteLN();
            _obtenerListaDeClientesLN = new ObtenerListaDeClientesLN();
            _obtenerClientePorIdLN = new ObtenerClientePorIdLN();
            _editarClienteLN = new EditarClienteLN();
        }
        public ActionResult ListarClientes()
        {
            List<ClienteDto> listaClientes = _obtenerListaDeClientesLN.Obtener();
            return View(listaClientes);
        }

        // GET: Clientes/Details/5
        public ActionResult DetallesCliente([Bind(Prefix = "id")] int identificacionCliente)
        {
            ClienteDto clienteEncontrado = _obtenerClientePorIdLN.ObtenerClientePorId(identificacionCliente);
            return View(clienteEncontrado);
        }

        // GET: Clientes/Create
        public ActionResult AgregarCliente()
        {
            return View();
        }

        // POST: Clientes/Create
        [HttpPost]
        public async Task<ActionResult> AgregarCliente(ClienteDto clienteAGuardar)
        {
            try
            {
                int cantidadDatosInsertados = await _registrarClienteLN.RegistrarCliente(clienteAGuardar);
                return RedirectToAction("ListarClientes");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Processing failed: {e.Message}");
                return View();
            }
        }

        // GET: Clientes/Edit/5
        public ActionResult EditarCliente([Bind(Prefix = "id")] int identificacionCliente)
        {
            ClienteDto clienteEncontrado = _obtenerClientePorIdLN.ObtenerClientePorId(identificacionCliente);
            return View(clienteEncontrado);
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        public async Task<ActionResult> EditarCliente([Bind(Prefix = "id")] int identificacionCliente, ClienteDto clienteAEditar)
        {
            try
            {
                int cantidadFilasAfectadas = await _editarClienteLN.EditarCliente(clienteAEditar);
                return RedirectToAction("ListarClientes");
            }
            catch
            {
                return View();
            }
        }

        // GET: Clientes/Delete/5
        public ActionResult EliminarCliente([Bind(Prefix = "id")] int identificacionCliente)
        {
            ClienteDto clienteEncontrado = _obtenerClientePorIdLN.ObtenerClientePorId(identificacionCliente);
            return View(clienteEncontrado);
        }

        // POST: Clientes/Delete/5
        [HttpPost]
        public ActionResult EliminarCliente([Bind(Prefix = "id")] int identificacionCliente, ClienteDto clienteAEliminar)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("ListarClientes");
            }
            catch
            {
                return View();
            }
        }
    }
}
