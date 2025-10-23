namespace Reserva_de_Vuelos
{
    partial class Registro
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbnombreusuario = new Label();
            txtnombrepasajero = new TextBox();
            btnreservar = new Button();
            btncancelar = new Button();
            SuspendLayout();
            // 
            // lbnombreusuario
            // 
            lbnombreusuario.AutoSize = true;
            lbnombreusuario.Location = new Point(56, 62);
            lbnombreusuario.Name = "lbnombreusuario";
            lbnombreusuario.Size = new Size(51, 15);
            lbnombreusuario.TabIndex = 0;
            lbnombreusuario.Text = "Nombre";
            // 
            // txtnombrepasajero
            // 
            txtnombrepasajero.Location = new Point(113, 59);
            txtnombrepasajero.Name = "txtnombrepasajero";
            txtnombrepasajero.Size = new Size(201, 23);
            txtnombrepasajero.TabIndex = 1;
            // 
            // btnreservar
            // 
            btnreservar.Location = new Point(77, 127);
            btnreservar.Name = "btnreservar";
            btnreservar.Size = new Size(75, 23);
            btnreservar.TabIndex = 2;
            btnreservar.Text = "Reservar";
            btnreservar.UseVisualStyleBackColor = true;
            btnreservar.Click += btnreservar_Click;
            // 
            // btncancelar
            // 
            btncancelar.Location = new Point(225, 127);
            btncancelar.Name = "btncancelar";
            btncancelar.Size = new Size(75, 23);
            btncancelar.TabIndex = 3;
            btncancelar.Text = "Cancelar";
            btncancelar.UseVisualStyleBackColor = true;
            btncancelar.Click += btncancelar_Click;
            // 
            // Registro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(378, 197);
            Controls.Add(btncancelar);
            Controls.Add(btnreservar);
            Controls.Add(txtnombrepasajero);
            Controls.Add(lbnombreusuario);
            Name = "Registro";
            Text = "Registro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbnombreusuario;
        private TextBox txtnombrepasajero;
        private Button btnreservar;
        private Button btncancelar;
    }
}