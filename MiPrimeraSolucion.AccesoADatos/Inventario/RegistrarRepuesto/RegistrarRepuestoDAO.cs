using MiPrimeraSolucion.AccesoADatos.Entidades;
using MiPrimeraSolucionIIIQ.Abstracciones.AccesoADatos.Inventario.RegistrarRepuestos;
using MiPrimeraSolucionIIIQ.Abstracciones.ModelosUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Inventario.Registrar
{
    public class RegistrarRepuestoDAO : IRegistrarRepuestoDAO
    {
        private Contexto _contexto;
        public RegistrarRepuestoDAO()
        {
            _contexto = new Contexto();
        }

        /*
         * Permite registrar un nuevo repuesto en el inventario.
         * Se crea un método asyncrónico para no bloquear el hilo principal durante la operación de guardado en la base de datos.
         * Recibe un objeto de tipo InventarioDto (Dato configurado en la vista) que contiene los datos del repuesto a registrar.
         * Se convierte el objeto DTO a un objeto DAO utilizando el método ConvertirObjetoEntidad.
         */
        public async Task<int> Registrar(InventarioDto inventarioAGuardar) {
            InventarioDAO inventarioConvertidoEnDAO = ConvertirObjetoEntidad(inventarioAGuardar);
            _contexto.Inventarios.Add(inventarioConvertidoEnDAO);
            int cantidadFilasAfectadas = await _contexto.SaveChangesAsync();
            return cantidadFilasAfectadas;
        }

        private InventarioDAO ConvertirObjetoEntidad(InventarioDto inventarioAGuardar) { 
            return new InventarioDAO
            {
                codigoDelRepuesto = inventarioAGuardar.codigoDelRepuesto,
                nombreDelRepuesto = inventarioAGuardar.nombreDelRepuesto,
                marcaDelRepuesto = inventarioAGuardar.marcaDelRepuesto,
                vehiculo = inventarioAGuardar.vehiculo,
                modelo = inventarioAGuardar.modelo,
                anio = inventarioAGuardar.anio,
                cantidad = inventarioAGuardar.cantidad,
                fechaDeRegistro = inventarioAGuardar.fechaDeRegistro,
                fechaDeModificacion = inventarioAGuardar.fechaDeModificacion,
                estado = inventarioAGuardar.estado
            };

        }

    }
}
