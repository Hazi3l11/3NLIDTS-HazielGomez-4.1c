using System;
using System.Text;
using System.Windows.Forms;

namespace _3NLIDTS_HazielGomez_4._1  
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Botón Borrar
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            // Limpiar todos los TextBox
            tbNombre.Clear();
            tbApellido.Clear();
            tbEdad.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();

            // Limpiar selección de género
            rbFemenino.Checked = false;
            rbMaculino.Checked = false;

            MessageBox.Show("Campos borrados correctamente", "Limpieza",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Botón Guardar
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(tbNombre.Text) ||
                string.IsNullOrWhiteSpace(tbApellido.Text) ||
                string.IsNullOrWhiteSpace(tbEdad.Text) ||
                string.IsNullOrWhiteSpace(tbEstatura.Text) ||
                string.IsNullOrWhiteSpace(tbTelefono.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos antes de guardar.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar edad y estatura numéricas
            if (!int.TryParse(tbEdad.Text, out int edad) || edad <= 0)
            {
                MessageBox.Show("Ingrese una edad válida.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!float.TryParse(tbEstatura.Text, out float estatura) || estatura <= 0)
            {
                MessageBox.Show("Ingrese una estatura válida.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Determinar género
            string genero = rbMaculino.Checked ? "Masculino" :
                            rbFemenino.Checked ? "Femenino" : "No especificado";

            // Armar datos con StringBuilder
            StringBuilder datos = new StringBuilder();
            datos.AppendLine($"Nombre: {tbNombre.Text}");
            datos.AppendLine($"Apellidos: {tbApellido.Text}");
            datos.AppendLine($"Edad: {edad}");
            datos.AppendLine($"Estatura: {estatura} m");
            datos.AppendLine($"Teléfono: {tbTelefono.Text}");
            datos.AppendLine($"Género: {genero}");

            // Mostrar resultado
            MessageBox.Show(datos.ToString(), "Valores Registrados",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
