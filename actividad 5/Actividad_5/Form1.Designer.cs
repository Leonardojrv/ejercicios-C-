namespace Actividad_5
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tB_num1 = new System.Windows.Forms.TextBox();
            this.tB_num2 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.l_resultado = new System.Windows.Forms.Label();
            this.button_suma = new System.Windows.Forms.Button();
            this.button_resta = new System.Windows.Forms.Button();
            this.button_multiplicar = new System.Windows.Forms.Button();
            this.button_dividir = new System.Windows.Forms.Button();
            this.button_limpiar = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // tB_num1
            // 
            this.tB_num1.Location = new System.Drawing.Point(104, 87);
            this.tB_num1.Name = "tB_num1";
            this.tB_num1.Size = new System.Drawing.Size(100, 20);
            this.tB_num1.TabIndex = 0;
            // 
            // tB_num2
            // 
            this.tB_num2.Location = new System.Drawing.Point(104, 144);
            this.tB_num2.Name = "tB_num2";
            this.tB_num2.Size = new System.Drawing.Size(100, 20);
            this.tB_num2.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(100, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 24);
            this.label1.TabIndex = 2;
            this.label1.Text = "Calculadora";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(101, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(196, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "Ingrese el primer numero";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(101, 123);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(196, 18);
            this.label3.TabIndex = 4;
            this.label3.Text = "Ingrese el primer numero";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(101, 187);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 18);
            this.label4.TabIndex = 5;
            this.label4.Text = "Resultado: ";
            // 
            // l_resultado
            // 
            this.l_resultado.AutoSize = true;
            this.l_resultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_resultado.ForeColor = System.Drawing.Color.Black;
            this.l_resultado.Location = new System.Drawing.Point(201, 187);
            this.l_resultado.Name = "l_resultado";
            this.l_resultado.Size = new System.Drawing.Size(52, 18);
            this.l_resultado.TabIndex = 6;
            this.l_resultado.Text = "label5";
            // 
            // button_suma
            // 
            this.button_suma.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_suma.Location = new System.Drawing.Point(39, 229);
            this.button_suma.Name = "button_suma";
            this.button_suma.Size = new System.Drawing.Size(85, 37);
            this.button_suma.TabIndex = 7;
            this.button_suma.Text = "SUMA";
            this.button_suma.UseVisualStyleBackColor = true;
            this.button_suma.Click += new System.EventHandler(this.button_suma_Click);
            // 
            // button_resta
            // 
            this.button_resta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_resta.Location = new System.Drawing.Point(140, 229);
            this.button_resta.Name = "button_resta";
            this.button_resta.Size = new System.Drawing.Size(85, 37);
            this.button_resta.TabIndex = 8;
            this.button_resta.Text = "RESTA";
            this.button_resta.UseVisualStyleBackColor = true;
            this.button_resta.Click += new System.EventHandler(this.button_resta_Click);
            // 
            // button_multiplicar
            // 
            this.button_multiplicar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_multiplicar.Location = new System.Drawing.Point(140, 272);
            this.button_multiplicar.Name = "button_multiplicar";
            this.button_multiplicar.Size = new System.Drawing.Size(137, 37);
            this.button_multiplicar.TabIndex = 9;
            this.button_multiplicar.Text = "MULTIPLICAR";
            this.button_multiplicar.UseVisualStyleBackColor = true;
            this.button_multiplicar.Click += new System.EventHandler(this.button_multiplicar_Click);
            // 
            // button_dividir
            // 
            this.button_dividir.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_dividir.Location = new System.Drawing.Point(39, 272);
            this.button_dividir.Name = "button_dividir";
            this.button_dividir.Size = new System.Drawing.Size(95, 37);
            this.button_dividir.TabIndex = 10;
            this.button_dividir.Text = "DIVIDIR";
            this.button_dividir.UseVisualStyleBackColor = true;
            this.button_dividir.Click += new System.EventHandler(this.button_dividir_Click);
            // 
            // button_limpiar
            // 
            this.button_limpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_limpiar.Location = new System.Drawing.Point(324, 272);
            this.button_limpiar.Name = "button_limpiar";
            this.button_limpiar.Size = new System.Drawing.Size(78, 36);
            this.button_limpiar.TabIndex = 11;
            this.button_limpiar.Text = "Limpiar";
            this.button_limpiar.UseVisualStyleBackColor = true;
            this.button_limpiar.Click += new System.EventHandler(this.button_limpiar_Click);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(324, 66);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(155, 108);
            this.listBox1.TabIndex = 12;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(668, 346);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.button_limpiar);
            this.Controls.Add(this.button_dividir);
            this.Controls.Add(this.button_multiplicar);
            this.Controls.Add(this.button_resta);
            this.Controls.Add(this.button_suma);
            this.Controls.Add(this.l_resultado);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tB_num2);
            this.Controls.Add(this.tB_num1);
            this.Name = "Form1";
            this.Text = "Calculadora";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tB_num1;
        private System.Windows.Forms.TextBox tB_num2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label l_resultado;
        private System.Windows.Forms.Button button_suma;
        private System.Windows.Forms.Button button_resta;
        private System.Windows.Forms.Button button_multiplicar;
        private System.Windows.Forms.Button button_dividir;
        private System.Windows.Forms.Button button_limpiar;
        private System.Windows.Forms.ListBox listBox1;
    }
}

