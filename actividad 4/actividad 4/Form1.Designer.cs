namespace actividad_4
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnagregar = new Button();
            btneliminar = new Button();
            tb_nombre = new TextBox();
            tb_telefono = new TextBox();
            tb_correo = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(322, 63);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(388, 150);
            dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(124, 21);
            label1.Name = "label1";
            label1.Size = new Size(117, 15);
            label1.TabIndex = 1;
            label1.Text = "agenda de contactos";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(124, 63);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 2;
            label2.Text = "nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(124, 119);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 3;
            label3.Text = "telefono";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(124, 177);
            label4.Name = "label4";
            label4.Size = new Size(41, 15);
            label4.TabIndex = 4;
            label4.Text = "correo";
            // 
            // btnagregar
            // 
            btnagregar.Location = new Point(229, 242);
            btnagregar.Name = "btnagregar";
            btnagregar.Size = new Size(75, 23);
            btnagregar.TabIndex = 5;
            btnagregar.Text = "agregar";
            btnagregar.UseVisualStyleBackColor = true;
            btnagregar.Click += btnagregar_Click;
            // 
            // btneliminar
            // 
            btneliminar.Location = new Point(322, 242);
            btneliminar.Name = "btneliminar";
            btneliminar.Size = new Size(75, 23);
            btneliminar.TabIndex = 6;
            btneliminar.Text = "eliminar";
            btneliminar.UseVisualStyleBackColor = true;
            btneliminar.Click += btneliminar_Click;
            // 
            // tb_nombre
            // 
            tb_nombre.Location = new Point(124, 81);
            tb_nombre.Name = "tb_nombre";
            tb_nombre.Size = new Size(100, 23);
            tb_nombre.TabIndex = 7;
            // 
            // tb_telefono
            // 
            tb_telefono.Location = new Point(124, 137);
            tb_telefono.Name = "tb_telefono";
            tb_telefono.Size = new Size(100, 23);
            tb_telefono.TabIndex = 8;
            // 
            // tb_correo
            // 
            tb_correo.Location = new Point(124, 195);
            tb_correo.Name = "tb_correo";
            tb_correo.Size = new Size(100, 23);
            tb_correo.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(739, 304);
            Controls.Add(tb_correo);
            Controls.Add(tb_telefono);
            Controls.Add(tb_nombre);
            Controls.Add(btneliminar);
            Controls.Add(btnagregar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnagregar;
        private Button btneliminar;
        private TextBox tb_nombre;
        private TextBox tb_telefono;
        private TextBox tb_correo;
    }
}
