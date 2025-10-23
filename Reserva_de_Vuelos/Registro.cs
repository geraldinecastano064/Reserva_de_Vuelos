using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reserva_de_Vuelos
{
    public partial class Registro : Form
    {
        public string NombreIngresado { get; private set; }
        public Registro()
        {
            InitializeComponent();
        }

        private void btncancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnreservar_Click(object sender, EventArgs e)
        {

            NombreIngresado = txtnombrepasajero.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
