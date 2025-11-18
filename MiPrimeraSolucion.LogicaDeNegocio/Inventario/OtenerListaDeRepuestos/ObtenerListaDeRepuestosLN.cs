using MiPrimeraSolucion.AccesoADatos.ObtenerListaDeRepuestos;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Inventario.ObtenerListaDeRepuestos;
using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Inventario.ObtenerListaDeRepuestos;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Inventario.ListaDeRepuestos
{
    public class ObtenerListaDeRepuestosLN : IObtenerListaDeRepuestosLN
    {
        private readonly IObtenerListaDeRepuestosDAO _obtenerListaDeRepuestosDAO;

        public ObtenerListaDeRepuestosLN()
        {
            _obtenerListaDeRepuestosDAO = new ObtenerListaDeRepuestosDAO();
        }

        public List<InventarioDto> Obtener()
        {
            List<InventarioDto> listaDeRepuestos = _obtenerListaDeRepuestosDAO.Obtener();
            return listaDeRepuestos;
        }
    }
}
