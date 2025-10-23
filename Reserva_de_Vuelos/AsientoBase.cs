using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reserva_de_Vuelos
{
    public abstract class AsientoBase
    {
        public string Codigo { get; set; }
        public bool Ocupado { get; set; }
        public string NombrePasajero { get; set; }

        public AsientoBase(string codigo)
        {
            Codigo = codigo;
            Ocupado = false;
            NombrePasajero = string.Empty;
        }

        // Método abstracto que se implementará diferente según el tipo de asiento
        public abstract void Reservar(Button boton, ComboBox listapasajeros);
    }
}

