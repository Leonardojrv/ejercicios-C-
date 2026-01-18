using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Operar(string operacion)
        {
            double num1, num2, resultado = 0;

            // Validar que los campos no estén vacíos y que sean números válidos
            if (!double.TryParse(tB_num1.Text, out num1) || !double.TryParse(tB_num2.Text, out num2))
            {
                MessageBox.Show("Por favor ingrese solo números válidos.");
                return;
            }

            // Realizar la operación
            switch (operacion)
            {
                case "SUMA":
                    resultado = num1 + num2;
                    break;

                case "RESTA":
                    resultado = num1 - num2;
                    break;

                case "MULTIPLICAR":
                    resultado = num1 * num2;
                    break;

                case "DIVIDIR":
                    if (num2 == 0)
                    {
                        MessageBox.Show("No se puede dividir entre 0.");
                        return;
                    }
                    resultado = num1 / num2;
                    break;
            }

            // Mostrar resultado en el label
            l_resultado.Text = resultado.ToString();

            // Convertir el texto a símbolo matemático
            string op = "?";
            if (operacion == "SUMA") op = "+";
            else if (operacion == "RESTA") op = "-";
            else if (operacion == "MULTIPLICAR") op = "*";
            else if (operacion == "DIVIDIR") op = "/";

            // Agregar al historial
            listBox1.Items.Add($"{num1} {op} {num2} = {resultado}");
            
        }

        // BOTONES
        private void button_suma_Click(object sender, EventArgs e) => Operar("SUMA");
        private void button_resta_Click(object sender, EventArgs e) => Operar("RESTA");
        private void button_multiplicar_Click(object sender, EventArgs e) => Operar("MULTIPLICAR");
        private void button_dividir_Click(object sender, EventArgs e) => Operar("DIVIDIR");

        private void button_limpiar_Click(object sender, EventArgs e)
        {
            tB_num1.Clear();
            tB_num2.Clear();
            l_resultado.Text = "";      // Borra el resultado
            listBox1.Items.Clear();     // Borra el historial completo
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }


    }
}
