using System;
using System.Windows.Forms;

namespace Administrador_De_Stock
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            btn_cont.Click += Btn_cont_Click; // Registrar
            btn_ini.Click += Btn_ini_Click;   // Ir al login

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

            if (UsuarioData.Usuarios.ContainsKey(usuario))
            {
                MessageBox.Show("El usuario ya existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UsuarioData.Usuarios.Add(usuario, contra);

            MessageBox.Show("Usuario registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            tb_usuario.Clear();
            tb_contra.Clear();
        }

        private void Btn_ini_Click(object sender, EventArgs e)
        {
            Form3 loginForm = new Form3();
            loginForm.Show();
            this.Hide();
        }
    }
}
