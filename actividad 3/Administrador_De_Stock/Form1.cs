using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Administrador_De_Stock
{
    public partial class Form1 : Form
    {
        private Inventario inventario;

        public Form1()
        {
            InitializeComponent();
            inventario = new Inventario();
            InicializarDataGridView();
            ActualizarDataGridView();

            // Vinculamos el evento CellValueChanged
            dataGridView1.CellValueChanged += dataGridView1_CellValueChanged;
        }

        private void InicializarDataGridView()
        {
            if (dataGridView1.Columns.Count == 0)
            {
                dataGridView1.Columns.Add("ID", "Id del producto");
                dataGridView1.Columns.Add("Nombre", "Nombre del Producto");
                dataGridView1.Columns.Add("Cantidad", "Cantidad en stock");
                dataGridView1.Columns.Add("Precio", "Precio Unitario");
                dataGridView1.Columns.Add("Fven", "Fecha de vencimiento");
                dataGridView1.Columns.Add("Total", "Total");

                // Hacer la columna 'Total' de solo lectura
                dataGridView1.Columns["Total"].ReadOnly = true;
            }

            dataGridView1.Columns["Cantidad"].ReadOnly = false;
            dataGridView1.Columns["Precio"].ReadOnly = false;
        }


        // Actualizar el DataGridView con los productos del inventario
        private void ActualizarDataGridView()
        {
            dataGridView1.Rows.Clear();

            foreach (var producto in inventario.ObtenerProductos())
            {
                dataGridView1.Rows.Add(
                    producto.Id,
                    producto.Nombre,
                    producto.Cantidad,
                    producto.PrecioUnitario,
                    producto.FechaVencimiento,
                    producto.Total
                );
            }

            l_total.Text = $"Total: {inventario.ObtenerValorTotal():C}";
        }


        // Validar los datos introducidos
        private bool ValidarDatos(string nombre, string cantidadStr, string precioStr)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return false;
            if (!int.TryParse(cantidadStr, out int cantidad) || cantidad <= 0) return false;
            if (!decimal.TryParse(precioStr, out decimal precio) || precio <= 0) return false;
            return true;
        }

        // Evento para agregar un producto
        private void button_agrearProd_Click(object sender, EventArgs e)
        {
            string id = tb_idprod.Text;
            string nombre = tB_nomProd.Text;
            string cantidadStr = tB_cantidadProd.Text;
            string precioStr = tB_precioProd.Text;
            string fechaVenc = Fven.Text;

            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("El ID del producto es obligatorio.");
                return;
            }

            if (ValidarDatos(nombre, cantidadStr, precioStr))
            {
                int cantidad = int.Parse(cantidadStr);
                decimal precio = decimal.Parse(precioStr);

                inventario.AgregarProducto(id, nombre, cantidad, precio, fechaVenc);

                ActualizarDataGridView();

                tb_idprod.Clear();
                tB_nomProd.Clear();
                tB_cantidadProd.Clear();
                tB_precioProd.Clear();
                Fven.Clear();
            }
            else
            {
                MessageBox.Show("Datos inválidos. Verifica nombre, cantidad y precio.");
            }
        }


        // Evento para eliminar un producto seleccionado
        private void button_eliminarProd_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int index = dataGridView1.SelectedRows[0].Index;
                inventario.EliminarProducto(index);
                ActualizarDataGridView(); // Actualizar el DataGridView
            }
        }

        // Evento para modificar un producto seleccionado
        private void button_modificarProd_Click(object sender, EventArgs e)
        {
            // Verificar si se ha seleccionado una fila en el DataGridView
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Obtener el índice de la fila seleccionada
                int index = dataGridView1.SelectedRows[0].Index;

                // Obtener el producto correspondiente en el inventario
                var producto = inventario.ObtenerProducto(index);

                // Asegurarnos de que el producto no sea nulo
                if (producto != null)
                {
                    // Cargar los datos del producto en los TextBox para editar
                    tB_nomProd.Text = producto.Nombre;
                    tB_cantidadProd.Text = producto.Cantidad.ToString();
                    tB_precioProd.Text = producto.PrecioUnitario.ToString("F2");
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un producto para modificar.");
            }
        }

        // Evento para guardar los datos en CSV y TXT
        private void button_guardar_Click(object sender, EventArgs e)
        {
            // Selección de la carpeta para guardar el archivo
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Archivos CSV (*.csv)|*.csv|Archivos de Texto (*.txt)|*.txt";
            saveFileDialog.Title = "Guardar Inventario";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;
                string extension = Path.GetExtension(filePath).ToLower();

                // Guardar en formato CSV
                if (extension == ".csv")
                {
                    GuardarComoCSV(filePath);
                }
                // Guardar en formato TXT
                else if (extension == ".txt")
                {
                    GuardarComoTXT(filePath);
                }
            }
        }

        // Método para guardar como CSV
        private void GuardarComoCSV(string filePath)
        {
            StringBuilder sb = new StringBuilder();

            // Escribir encabezado
            sb.AppendLine("Nombre del Producto,Cantidad,Precio Unitario,Total");

            // Escribir los productos
            foreach (var producto in inventario.ObtenerProductos())
            {
                sb.AppendLine($"{producto.Nombre},{producto.Cantidad},{producto.PrecioUnitario},{producto.Total}");
            }

            // Guardar el archivo CSV
            File.WriteAllText(filePath, sb.ToString());
            MessageBox.Show("Inventario guardado como CSV.");
        }

        // Método para guardar como TXT
        private void GuardarComoTXT(string filePath)
        {
            StringBuilder sb = new StringBuilder();

            // Escribir encabezado
            sb.AppendLine("Nombre del Producto\tCantidad\tPrecio Unitario\tTotal");

            // Escribir los productos
            foreach (var producto in inventario.ObtenerProductos())
            {
                sb.AppendLine($"{producto.Nombre}\t{producto.Cantidad}\t{producto.PrecioUnitario}\t{producto.Total}");
            }

            // Guardar el archivo TXT
            File.WriteAllText(filePath, sb.ToString());
            MessageBox.Show("Inventario guardado como TXT.");
        }

        // Evento para actualizar el inventario cuando se modifica una celda
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Verificar si la columna modificada es 'Cantidad' o 'Precio' (no es 'Total' porque esta columna no es editable)
            if (e.ColumnIndex == 1 || e.ColumnIndex == 2) // Índices de las columnas 'Cantidad' y 'Precio'
            {
                // Obtener el producto correspondiente de la lista de productos
                var producto = inventario.ObtenerProducto(e.RowIndex);

                if (producto != null)
                {
                    // Actualizar los valores basados en las celdas modificadas
                    if (e.ColumnIndex == 1) // Si la columna modificada es 'Cantidad'
                    {
                        if (int.TryParse(dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString(), out int cantidad))
                        {
                            producto.Cantidad = cantidad;
                        }
                    }
                    else if (e.ColumnIndex == 2) // Si la columna modificada es 'Precio'
                    {
                        if (decimal.TryParse(dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString(), out decimal precio))
                        {
                            producto.PrecioUnitario = precio;
                        }
                    }

                    // Recalcular el total del producto
                    producto.RecalcularTotal();

                    // Actualizar el DataGridView
                    ActualizarDataGridView();
                }
            }
        }

        private void btncargarcsv_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*";
            openFileDialog.Title = "Abrir Inventario desde CSV";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string rutaArchivo = openFileDialog.FileName;
                CargarDesdeCSV(rutaArchivo);
            }
        }

        private void CargarDesdeCSV(string path)
        {
            string[] lineas = File.ReadAllLines(path);

            if (lineas.Length > 1) // Al menos encabezado + 1 fila
            {
                // Limpiar inventario actual
                inventario = new Inventario();

                // Detectar si el separador es coma o punto y coma
                char separador = lineas[0].Contains(";") ? ';' : ',';

                // Leer filas desde la segunda línea (para saltar encabezado)
                for (int i = 1; i < lineas.Length; i++)
                {
                    string[] datos = lineas[i].Split(separador);

                    if (datos.Length >= 3) // Nombre, Cantidad, Precio
                    {
                        string nombre = datos[0];
                        if (int.TryParse(datos[1], out int cantidad) &&
                            decimal.TryParse(datos[2], out decimal precio))
                        {
                            inventario.AgregarProducto("", nombre, cantidad, precio, "");

                        }
                    }
                }

                // Actualizar el DataGridView
                ActualizarDataGridView();
                MessageBox.Show("Inventario cargado desde CSV.");
            }
            else
            {
                MessageBox.Show("El archivo CSV está vacío o no tiene datos válidos.");
            }
        }
    }
}
