using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
  
        }

        private void From1_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("Nombre", "Nombre del Alumno");
            dataGridView1.Columns.Add("Nota1", "Nota 1");
            dataGridView1.Columns.Add("Nota2", "Nota 2");
            dataGridView1.Columns.Add("Nota3", "Nota 3");
            dataGridView1.Columns.Add("Promedio", "Promedio");
            dataGridView1.Columns.Add("Estado", "Estado");

            
            dataGridView1.Columns["Nota1"].DefaultCellStyle.Format = "0.0";
            dataGridView1.Columns["Nota2"].DefaultCellStyle.Format = "0.0";
            dataGridView1.Columns["Nota3"].DefaultCellStyle.Format = "0.0";
            dataGridView1.Columns["Promedio"].DefaultCellStyle.Format = "0.0";

           
            dataGridView1.Columns["Nota1"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns["Nota2"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns["Nota3"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns["Promedio"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }


        private void button_calcular_Click_1(object sender, EventArgs e)
        {
            try
            {
                string nombre = tb_nombrea.Text.Trim();
                double nota1 = float.Parse(tb_nota1.Text);
                double nota2 = float.Parse(tb_nota2.Text);
                double nota3 = float.Parse(tb_nota3.Text);

                double promedio = Math.Round((nota1 + nota2 + nota3) / 3, 1);

                string estado = promedio >= 4.0 ? "Aprobado" : "Reprobado";

                dataGridView1.Rows.Add(
                    nombre,
                    Math.Round(nota1, 1),
                    Math.Round(nota2, 1),
                    Math.Round(nota3, 1),
                    promedio,
                    estado
                );

               
                tb_nombrea.Clear();
                tb_nota1.Clear();
                tb_nota2.Clear();
                tb_nota3.Clear();
                tb_nombrea.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void button_eliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                
                foreach (DataGridViewRow fila in dataGridView1.SelectedRows)
                {
                    if (!fila.IsNewRow)
                    {
                        dataGridView1.Rows.Remove(fila);
                    }
                }
            }
            else
            {
                MessageBox.Show("Selecciona un alumno para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button_exportar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog guardar = new SaveFileDialog();
            guardar.Filter = "Archivo de texto|*.txt|Archivo CSV|*.csv";
            guardar.Title = "Guardar datos en TXT o CSV";

            if (guardar.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();

                bool esCSV = Path.GetExtension(guardar.FileName).ToLower() == ".csv";
                string separador = esCSV ? ";" : "\t"; 

                
                for (int i = 0; i < dataGridView1.Columns.Count; i++)
                {
                    sb.Append(dataGridView1.Columns[i].HeaderText);
                    if (i < dataGridView1.Columns.Count - 1)
                        sb.Append(separador);
                }
                sb.AppendLine();

               
                foreach (DataGridViewRow fila in dataGridView1.Rows)
                {
                    if (!fila.IsNewRow)
                    {
                        for (int i = 0; i < dataGridView1.Columns.Count; i++)
                        {
                            string valor = fila.Cells[i].Value?.ToString() ?? "";
                            if (esCSV)
                            {
                                
                                if (valor.Contains(";") || valor.Contains("\""))
                                {
                                    valor = "\"" + valor.Replace("\"", "\"\"") + "\"";
                                }
                            }
                            sb.Append(valor);
                            if (i < dataGridView1.Columns.Count - 1)
                                sb.Append(separador);
                        }
                        sb.AppendLine();
                    }
                }

                
                File.WriteAllText(guardar.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Datos exportados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
