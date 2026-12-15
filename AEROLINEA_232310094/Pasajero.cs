using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AEROLINEA_232310094
{
    public class Pasajero
    {
        public long ine;
        public string nombre, correoElectronico;

        public Pasajero(long ine, string nombre, string correoElectronico)
        {
            this.ine = ine;
            this.nombre = nombre;
            this.correoElectronico = correoElectronico;
        }
    }
}
