using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace InventarioProductos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void CargarProductos()
        {
            using var db = new InventarioDbContext();
            var lista = db.Productos
                .OrderBy(p => p.id)
                .ToList();

            dgvProductos.DataSource = null;
            dgvProductos.DataSource = lista;
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtProducto.Clear();
            txtPrecio.Clear();
            txtStop.Clear();
            txtProducto.Focus();
        }

        // CREATE: Agregar producto
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProducto.Text))
            {
                MessageBox.Show("Escribe el nombre del producto.");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio < 0)
            {
                MessageBox.Show("Ingresa un precio válido.");
                return;
            }

            if (!int.TryParse(txtStop.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Ingresa un valor de stock válido.");
                return;
            }

            using var db = new InventarioDbContext();
            var nuevo = new Productos
            {
                Producto = txtProducto.Text.Trim(),
                Precio = precio,
                Stop = stock
            };

            db.Productos.Add(nuevo);
            db.SaveChanges();

            MessageBox.Show($"Producto guardado con ID {nuevo.id}.");
            LimpiarCampos();
            CargarProductos();
        }

        // READ: Listar todos
        private void btnListar_Click(object sender, EventArgs e)
        {
            CargarProductos();
        }

        // READ: Buscar por ID
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Ingresa un ID numérico válido para buscar.");
                return;
            }

            using var db = new InventarioDbContext();
            var prod = db.Productos.FirstOrDefault(p => p.id == id);

            if (prod == null)
            {
                MessageBox.Show("No se encontró un producto con ese ID.");
                return;
            }

            txtProducto.Text = prod.Producto;
            txtPrecio.Text = prod.Precio.ToString("0.##");
            txtStop.Text = prod.Stop.ToString();
            dgvProductos.DataSource = new List<Productos> { prod };
        }

        // UPDATE: Actualizar precio o stock por ID
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Ingresa el ID del producto a actualizar.");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal nuevoPrecio) || nuevoPrecio < 0)
            {
                MessageBox.Show("Ingresa un precio válido.");
                return;
            }

            if (!int.TryParse(txtStop.Text, out int nuevoStock) || nuevoStock < 0)
            {
                MessageBox.Show("Ingresa un stock válido.");
                return;
            }

            using var db = new InventarioDbContext();
            var prod = db.Productos.FirstOrDefault(p => p.id == id);

            if (prod == null)
            {
                MessageBox.Show("No existe un producto con ese ID.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtProducto.Text))
            {
                prod.Producto = txtProducto.Text.Trim();
            }

            prod.Precio = nuevoPrecio;
            prod.Stop = nuevoStock;

            db.SaveChanges();

            MessageBox.Show("Producto actualizado correctamente.");
            LimpiarCampos();
            CargarProductos();
        }

        // DELETE: Eliminar por ID
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Ingresa el ID del producto a eliminar.");
                return;
            }

            using var db = new InventarioDbContext();
            var prod = db.Productos.FirstOrDefault(p => p.id == id);

            if (prod == null)
            {
                MessageBox.Show("No se encontró un producto con ese ID.");
                return;
            }

            db.Productos.Remove(prod);
            db.SaveChanges();

            MessageBox.Show("Producto eliminado.");
            LimpiarCampos();
            CargarProductos();
        }
    }
}