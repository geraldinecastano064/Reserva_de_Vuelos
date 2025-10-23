namespace Reserva_de_Vuelos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                if (control is Button boton && boton.Name.StartsWith("btn"))
                {
                    boton.BackColor = System.Drawing.Color.LightGreen;
                }
            }

            listapasajeros.Items.Clear();

            MessageBox.Show("Todos los asientos han sido reiniciados.", "Reinicio completado",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            AsientoBase asiento = new AsientoSeleccionado("C1");
            asiento.Reservar(btnC1, listapasajeros);
        }

        private void Form1_Load(object sender, EventArgs e)//Inicia con todos los asientos disponibles
        {
            foreach (Control control in this.Controls)
            {
                if (control is Button && control.Text != "Reiniciar")
                {
                    control.BackColor = Color.LightGreen;
                }
            }
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnA1_Click(object sender, EventArgs e)
        {
            AsientoBase asiento = new AsientoSeleccionado("A1");
            asiento.Reservar(btnA1, listapasajeros);
        }

        private void btnA2_Click(object sender, EventArgs e)
        {
            AsientoBase asiento = new AsientoSeleccionado("A2");
            asiento.Reservar(btnA2, listapasajeros);
        }

        private void btnA3_Click(object sender, EventArgs e)
        {
            AsientoBase asiento = new AsientoSeleccionado("A3");
            asiento.Reservar(btnA3, listapasajeros);
        }

        private void btnB1_Click(object sender, EventArgs e)
        {
            AsientoBase asiento = new AsientoSeleccionado("B1");
            asiento.Reservar(btnB1, listapasajeros);
        }

        private void btnB2_Click(object sender, EventArgs e)
        {
            AsientoBase asiento = new AsientoSeleccionado("B2");
            asiento.Reservar(btnB2, listapasajeros);
        }

        private void btnB3_Click(object sender, EventArgs e)
        {
            AsientoBase asiento = new AsientoSeleccionado("B3");
            asiento.Reservar(btnB3, listapasajeros);
        }

        private void btnC2_Click(object sender, EventArgs e)
        {
            AsientoBase asiento = new AsientoSeleccionado("C2");
            asiento.Reservar(btnC2, listapasajeros);
        }

        private void btnC3_Click(object sender, EventArgs e)
        {
            AsientoBase asiento = new AsientoSeleccionado("C3");
            asiento.Reservar(btnC3, listapasajeros);
        }

        private void btnD4_Click(object sender, EventArgs e)
        {
            AsientoBase asiento = new AsientoSeleccionado("D4");
            asiento.Reservar(btnD4, listapasajeros);
        }

        private void btnD5_Click(object sender, EventArgs e)
        {
            AsientoBase asiento = new AsientoSeleccionado("D5");
            asiento.Reservar(btnD5, listapasajeros);
        }

        private void btnE4_Click(object sender, EventArgs e)
        {
            AsientoBase asiento = new AsientoSeleccionado("E4");
            asiento.Reservar(btnE4, listapasajeros);
        }

        private void btnE5_Click(object sender, EventArgs e)
        {
            AsientoBase asiento = new AsientoSeleccionado("E5");
            asiento.Reservar(btnE5, listapasajeros);
        }
    }
}
