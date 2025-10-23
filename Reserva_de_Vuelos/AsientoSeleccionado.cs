using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reserva_de_Vuelos
{
    public class AsientoSeleccionado:AsientoBase
    {
        public AsientoSeleccionado (string codigo) : base(codigo) { }

        public override void Reservar(Button boton, ComboBox listapasajeros)
        {
            Registro registro = new Registro();
            var resultado = registro.ShowDialog();

            if (resultado == DialogResult.OK)
            {
                Ocupado = true;
                NombrePasajero = registro.NombreIngresado;
                boton.BackColor = System.Drawing.Color.Red;

                listapasajeros.Items.Add(NombrePasajero + " - " + Codigo);
                MessageBox.Show("Asiento " + Codigo + " reservado exitosamente.");
            }
            else if (resultado == DialogResult.Cancel)
            {
                Ocupado = false;
                boton.BackColor = System.Drawing.Color.LightGreen;

                for (int i = listapasajeros.Items.Count - 1; i >= 0; i--)
                {
                    if (listapasajeros.Items[i].ToString().Contains($"Asiento {Codigo}"))
                    {
                        listapasajeros.Items.RemoveAt(i);
                    }
                }
                MessageBox.Show("Reserva del asiento " + Codigo + " cancelada.");
            }
        }
    }
}

