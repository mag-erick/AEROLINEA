using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AEROLINEA_232310094
{
    public class Boleto
    {
        public string viaje, clase, asiento;
        public DateTime hrSalida, hrLlegada;
        public double costoBoleto;

        public Boleto(string viaje, string clase, string asiento, DateTime hrSalida, DateTime hrLlegada, double costoBoleto)
        {
            this.viaje = viaje;
            this.clase = clase;
            this.asiento = asiento;
            this.hrSalida = hrSalida;
            this.hrLlegada = hrLlegada;
            this.costoBoleto = costoBoleto;
        }
    }
}
