namespace InventarioProductos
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtId = new TextBox();
            txtProducto = new TextBox();
            txtPrecio = new TextBox();
            txtStop = new TextBox();
            btnAgregar = new Button();
            btnListar = new Button();
            btnBuscar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            dgvProductos = new DataGridView();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(93, 43);
            label1.Name = "label1";
            label1.Size = new Size(37, 32);
            label1.TabIndex = 0;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(21, 76);
            label2.Name = "label2";
            label2.Size = new Size(110, 32);
            label2.TabIndex = 1;
            label2.Text = "Producto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F);
            label3.Location = new Point(54, 115);
            label3.Name = "label3";
            label3.Size = new Size(79, 32);
            label3.TabIndex = 2;
            label3.Text = "Precio";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F);
            label4.Location = new Point(73, 150);
            label4.Name = "label4";
            label4.Size = new Size(62, 32);
            label4.TabIndex = 3;
            label4.Text = "Stop";
            // 
            // txtId
            // 
            txtId.Location = new Point(136, 47);
            txtId.Name = "txtId";
            txtId.Size = new Size(125, 27);
            txtId.TabIndex = 4;
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(136, 81);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(125, 27);
            txtProducto.TabIndex = 5;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(137, 121);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(125, 27);
            txtPrecio.TabIndex = 6;
            // 
            // txtStop
            // 
            txtStop.Location = new Point(137, 157);
            txtStop.Name = "txtStop";
            txtStop.Size = new Size(125, 27);
            txtStop.TabIndex = 7;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.Black;
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(12, 196);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(102, 49);
            btnAgregar.TabIndex = 8;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnListar
            // 
            btnListar.BackColor = Color.Black;
            btnListar.ForeColor = Color.White;
            btnListar.Location = new Point(120, 196);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(111, 49);
            btnListar.TabIndex = 9;
            btnListar.Text = "Listar Todos";
            btnListar.UseVisualStyleBackColor = false;
            btnListar.Click += btnListar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.Black;
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(12, 251);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(109, 49);
            btnBuscar.TabIndex = 10;
            btnBuscar.Text = "Buscar por ID";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.Black;
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(127, 251);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(99, 49);
            btnActualizar.TabIndex = 11;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Black;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(73, 306);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(109, 49);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvProductos
            // 
            dgvProductos.BackgroundColor = Color.Black;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.GridColor = Color.White;
            dgvProductos.Location = new Point(268, 115);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.Size = new Size(520, 268);
            dgvProductos.TabIndex = 13;
            // 
            // pictureBox1
            // 
            pictureBox1.Enabled = false;
            pictureBox1.Image = Properties.Resources.ferrerz2;
            pictureBox1.Location = new Point(622, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(115, 103);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 14;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Maroon;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(dgvProductos);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnBuscar);
            Controls.Add(btnListar);
            Controls.Add(btnAgregar);
            Controls.Add(txtStop);
            Controls.Add(txtPrecio);
            Controls.Add(txtProducto);
            Controls.Add(txtId);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtId;
        private TextBox txtProducto;
        private TextBox txtPrecio;
        private TextBox txtStop;
        private Button btnAgregar;
        private Button btnListar;
        private Button btnBuscar;
        private Button btnActualizar;
        private Button btnEliminar;
        private DataGridView dgvProductos;
        private PictureBox pictureBox1;
    }
}
