using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Inventario.ObtenerListaDeRepuestos;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.ObtenerListaDeRepuestos
{
    public class ObtenerListaDeRepuestosDAO : IObtenerListaDeRepuestosDAO
    {
        private Contexto _contexto;

        public ObtenerListaDeRepuestosDAO()
        {
            _contexto = new Contexto();
        }

        public List<InventarioDto> Obtener()
        {
            List<InventarioDto> listaInventario =(from inventario in _contexto.Inventarios
                                                 select new InventarioDto
                                                 {
                                                     id = inventario.id,
                                                     codigoDelRepuesto = inventario.codigoDelRepuesto,
                                                     nombreDelRepuesto = inventario.nombreDelRepuesto,
                                                     marcaDelRepuesto = inventario.marcaDelRepuesto,
                                                     vehiculo = inventario.vehiculo,
                                                     modelo = inventario.modelo,
                                                     anio = inventario.anio,
                                                     cantidad = inventario.cantidad,
                                                     fechaDeRegistro = inventario.fechaDeRegistro,
                                                     fechaDeModificacion = inventario.fechaDeModificacion,
                                                     estado = inventario.estado,
                                                     //adjunto = inventario.Adjunto
                                                 }).ToList();
            return listaInventario;
        }
    }
}
