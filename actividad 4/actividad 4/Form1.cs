using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace actividad_4
{
    public partial class Form1 : Form
    {
        private List<Contacto> contactos = new List<Contacto>();

        public Form1()
        {
            InitializeComponent();

            // Configurar columnas del DataGridView
            dataGridView1.ColumnCount = 3;
            dataGridView1.Columns[0].Name = "Nombre";
            dataGridView1.Columns[1].Name = "Teléfono";
            dataGridView1.Columns[2].Name = "Correo";
        }

        public class Contacto
        {
            public string Nombre { get; set; }
            public string Telefono { get; set; }
            public string Correo { get; set; }
        }

        // BOTÓN AGREGAR (btnagregar)
        private void btnagregar_Click(object sender, EventArgs e)
        {
            string nombre = tb_nombre.Text.Trim();
            string telefono = tb_telefono.Text.Trim();
            string correo = tb_correo.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(telefono) ||
                string.IsNullOrWhiteSpace(correo))
            {
                MessageBox.Show("Por favor, completa todos los campos.");
                return;
            }

            if (!correo.Contains("@"))
            {
                MessageBox.Show("El correo debe contener un '@'.");
                return;
            }

            Contacto nuevo = new Contacto
            {
                Nombre = nombre,
                Telefono = telefono,
                Correo = correo
            };

            contactos.Add(nuevo);
            dataGridView1.Rows.Add(nuevo.Nombre, nuevo.Telefono, nuevo.Correo);

            MessageBox.Show("Contacto agregado correctamente.");
            LimpiarCampos();
        }

        // BOTÓN ELIMINAR (btneliminar)
        private void btneliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un contacto para eliminar.");
                return;
            }

            int index = dataGridView1.CurrentRow.Index;

            if (index >= 0 && index < contactos.Count)
            {
                contactos.RemoveAt(index);
                dataGridView1.Rows.RemoveAt(index);
                MessageBox.Show("Contacto eliminado.");
            }
        }

        // BOTÓN LIMPIAR (btnlimpiar)
        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            tb_nombre.Clear();
            tb_telefono.Clear();
            tb_correo.Clear();
        }

        // Al cerrar el formulario
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            MessageBox.Show($"Se agregaron {contactos.Count} contactos en total.",
                            "Resumen",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }
    }
}
