namespace Administrador_De_Stock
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tB_nomProd = new System.Windows.Forms.TextBox();
            this.tB_cantidadProd = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tB_precioProd = new System.Windows.Forms.TextBox();
            this.button_agrearProd = new System.Windows.Forms.Button();
            this.button_eliminarProd = new System.Windows.Forms.Button();
            this.l_total = new System.Windows.Forms.Label();
            this.button_guardar = new System.Windows.Forms.Button();
            this.btncargarcsv = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.Fven = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tb_idprod = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(294, 9);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(431, 255);
            this.dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(56, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(189, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Ingreso de Stock";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(58, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(163, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "Nombre de producto";
            // 
            // tB_nomProd
            // 
            this.tB_nomProd.Location = new System.Drawing.Point(61, 112);
            this.tB_nomProd.Name = "tB_nomProd";
            this.tB_nomProd.Size = new System.Drawing.Size(125, 20);
            this.tB_nomProd.TabIndex = 3;
            // 
            // tB_cantidadProd
            // 
            this.tB_cantidadProd.Location = new System.Drawing.Point(61, 158);
            this.tB_cantidadProd.Name = "tB_cantidadProd";
            this.tB_cantidadProd.Size = new System.Drawing.Size(125, 20);
            this.tB_cantidadProd.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(58, 181);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 18);
            this.label4.TabIndex = 6;
            this.label4.Text = "Precio";
            // 
            // tB_precioProd
            // 
            this.tB_precioProd.Location = new System.Drawing.Point(61, 202);
            this.tB_precioProd.Name = "tB_precioProd";
            this.tB_precioProd.Size = new System.Drawing.Size(125, 20);
            this.tB_precioProd.TabIndex = 7;
            // 
            // button_agrearProd
            // 
            this.button_agrearProd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_agrearProd.Location = new System.Drawing.Point(160, 283);
            this.button_agrearProd.Name = "button_agrearProd";
            this.button_agrearProd.Size = new System.Drawing.Size(85, 37);
            this.button_agrearProd.TabIndex = 8;
            this.button_agrearProd.Text = "Agregar";
            this.button_agrearProd.UseVisualStyleBackColor = true;
            this.button_agrearProd.Click += new System.EventHandler(this.button_agrearProd_Click);
            // 
            // button_eliminarProd
            // 
            this.button_eliminarProd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_eliminarProd.Location = new System.Drawing.Point(755, 41);
            this.button_eliminarProd.Name = "button_eliminarProd";
            this.button_eliminarProd.Size = new System.Drawing.Size(85, 37);
            this.button_eliminarProd.TabIndex = 9;
            this.button_eliminarProd.Text = "Eliminar";
            this.button_eliminarProd.UseVisualStyleBackColor = true;
            this.button_eliminarProd.Click += new System.EventHandler(this.button_eliminarProd_Click);
            // 
            // l_total
            // 
            this.l_total.AutoSize = true;
            this.l_total.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_total.Location = new System.Drawing.Point(312, 283);
            this.l_total.Name = "l_total";
            this.l_total.Size = new System.Drawing.Size(51, 18);
            this.l_total.TabIndex = 10;
            this.l_total.Text = "Total:";
            // 
            // button_guardar
            // 
            this.button_guardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_guardar.Location = new System.Drawing.Point(755, 95);
            this.button_guardar.Name = "button_guardar";
            this.button_guardar.Size = new System.Drawing.Size(85, 37);
            this.button_guardar.TabIndex = 12;
            this.button_guardar.Text = "Guardar";
            this.button_guardar.UseVisualStyleBackColor = true;
            this.button_guardar.Click += new System.EventHandler(this.button_guardar_Click);
            // 
            // btncargarcsv
            // 
            this.btncargarcsv.Location = new System.Drawing.Point(755, 149);
            this.btncargarcsv.Name = "btncargarcsv";
            this.btncargarcsv.Size = new System.Drawing.Size(85, 37);
            this.btncargarcsv.TabIndex = 13;
            this.btncargarcsv.Text = "cargar CSV";
            this.btncargarcsv.UseVisualStyleBackColor = true;
            this.btncargarcsv.Click += new System.EventHandler(this.btncargarcsv_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(58, 225);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(167, 18);
            this.label5.TabIndex = 14;
            this.label5.Text = "fecha de vencimiento";
            // 
            // Fven
            // 
            this.Fven.Location = new System.Drawing.Point(61, 246);
            this.Fven.Name = "Fven";
            this.Fven.Size = new System.Drawing.Size(125, 20);
            this.Fven.TabIndex = 15;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(58, 41);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(119, 18);
            this.label6.TabIndex = 16;
            this.label6.Text = "ID de producto";
            // 
            // tb_idprod
            // 
            this.tb_idprod.Location = new System.Drawing.Point(61, 62);
            this.tb_idprod.Name = "tb_idprod";
            this.tb_idprod.Size = new System.Drawing.Size(125, 20);
            this.tb_idprod.TabIndex = 17;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(58, 137);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(144, 18);
            this.label3.TabIndex = 4;
            this.label3.Text = "Cantidad en stock";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(858, 348);
            this.Controls.Add(this.tb_idprod);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.Fven);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btncargarcsv);
            this.Controls.Add(this.button_guardar);
            this.Controls.Add(this.l_total);
            this.Controls.Add(this.button_eliminarProd);
            this.Controls.Add(this.button_agrearProd);
            this.Controls.Add(this.tB_precioProd);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tB_cantidadProd);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tB_nomProd);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tB_nomProd;
        private System.Windows.Forms.TextBox tB_cantidadProd;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tB_precioProd;
        private System.Windows.Forms.Button button_agrearProd;
        private System.Windows.Forms.Button button_eliminarProd;
        private System.Windows.Forms.Label l_total;
        private System.Windows.Forms.Button button_guardar;
        private System.Windows.Forms.Button btncargarcsv;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox Fven;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tb_idprod;
        private System.Windows.Forms.Label label3;
    }
}

