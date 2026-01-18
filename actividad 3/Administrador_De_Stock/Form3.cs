using System;
using System.Windows.Forms;

namespace Administrador_De_Stock
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();

            btn_cont.Click += Btn_cont_Click; // Iniciar sesión
            btn_res.Click += Btn_regis_Click; // Ir a registro

            tb_contra.PasswordChar = '●';
        }

        private void Btn_cont_Click(object sender, EventArgs e)
        {
            string usuario = tb_usuario.Text.Trim();
            string contra = tb_contra.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contra))
            {
                MessageBox.Show("Debe completar todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (UsuarioData.Usuarios.ContainsKey(usuario) && UsuarioData.Usuarios[usuario] == contra)
            {
                MessageBox.Show("Inicio de sesión exitoso.", "Bienvenido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form1 menu = new Form1(); 
                menu.Show();              
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btn_regis_Click(object sender, EventArgs e)
        {
            Form2 registro = new Form2();
            registro.Show();
            this.Hide();
        }
    }
}
