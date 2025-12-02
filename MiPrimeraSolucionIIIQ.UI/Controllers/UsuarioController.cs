using MiPrimeraSolucion.LogicaDeNegocio.Usuario.ListarUsuario;
using MiPrimeraSolucion.LogicaDeNegocio.Usuario.RegistrarUsuario;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Cliente.RegistrarCliente;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Usuario.ListarUsuario;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Usuario.RegistrarUsuario;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace MiPrimeraSolucionIIIQ.UI.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly IRegistrarUsuarioLN _registrarUsuarioLN;
        private readonly IListarUsuarioLN _listarUsuarioLN;

        public UsuarioController()
        {
            _registrarUsuarioLN = new RegistrarUsuarioLN();
            _listarUsuarioLN = new ListarUsuarioLN();
        }

        // GET: Usuario
        public ActionResult ListarUsuarios()
        {
            List<UsuarioDto> listaUsuarios = _listarUsuarioLN.Ejecutar();
            return View(listaUsuarios);
        }

        public ActionResult VistaParcialListarUsuarios()
        {
            List<UsuarioDto> listaUsuarios = _listarUsuarioLN.Ejecutar();
            return PartialView("_VistaParcialListarUsuarios", listaUsuarios);
        }

        // GET: Usuario/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Usuario/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Usuario/Create
        [HttpPost]
        public async Task<ActionResult> Create(UsuarioDto usuarioAGuardar)
        {
            try
            {
                int cantidadRegistrosAfectados = await _registrarUsuarioLN.Guardar(usuarioAGuardar);

                return RedirectToAction("ListarUsuarios");
            }
            catch
            {
                return View();
            }
        }

        // GET: Usuario/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Usuario/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("ListarUsuarios");
            }
            catch
            {
                return View();
            }
        }

        // GET: Usuario/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Usuario/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("ListarUsuarios");
            }
            catch
            {
                return View();
            }
        }
    }
}
