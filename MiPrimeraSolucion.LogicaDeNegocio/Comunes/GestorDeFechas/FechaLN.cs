using MiPrimeraSolucionIIIQ.Abstracciones.LogicaDeNegocios.Comunes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Comunes.GestorDeFechas
{
    public class FechaLN : IFechaLN
    {
        public DateTime ObtenerFechaActual() 
        {
            int zonaHoraria = int.Parse(ConfigurationManager.AppSettings["zonaHoraria"]);
            return DateTime.UtcNow.AddHours(zonaHoraria);
        }
    }
}
