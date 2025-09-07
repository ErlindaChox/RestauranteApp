using System;
using System.ComponentModel;   // BindingList
using System.Drawing;          // Point, Size
using System.Linq;             // Any
using System.Windows.Forms;
using RestauranteApp.Models;

namespace RestauranteApp
{
    // Form por código (sin diseñador)
    public class FormCategoria : Form
    {
        // Controles (null-forgiving porque se crean en InitializeComponent)
        private DataGridView dgvCategorias = null!;
        private TextBox txtNombre = null!;
        private Label lblNombre = null!;
        private Button btnAgregar = null!;
        private Button btnEditar = null!;
        private Button btnEliminar = null!;

        // Datos en memoria
        private readonly BindingList<Categoria> categorias = new();
        private int nextId = 1;

        public FormCategoria()
        {
            InitializeComponent();
            dgvCategorias.DataSource = categorias;
        }

        private void InitializeComponent()
        {
            // Form
            this.Text = "Categorías";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(720, 420);
            this.Font = new Font("Segoe UI", 9F);

            // Grid
            dgvCategorias = new DataGridView
            {
                Name = "dgvCategorias",
                Location = new Point(10, 10),
                Size = new Size(700, 260),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            dgvCategorias.SelectionChanged += dgvCategorias_SelectionChanged;

            // Label
            lblNombre = new Label { AutoSize = true, Text = "Nombre:", Location = new Point(10, 290) };

            // TextBox
            txtNombre = new TextBox { Name = "txtNombre", Location = new Point(80, 286), Size = new Size(300, 23) };

            // Botones
            btnAgregar = new Button { Name = "btnAgregar", Text = "Agregar", Size = new Size(90, 28), Location = new Point(400, 284) };
            btnEditar = new Button { Name = "btnEditar", Text = "Editar", Size = new Size(90, 28), Location = new Point(500, 284) };
            btnEliminar = new Button { Name = "btnEliminar", Text = "Eliminar", Size = new Size(90, 28), Location = new Point(600, 284) };

            btnAgregar.Click += btnAgregar_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;

            // Agregar controles
            this.Controls.Add(dgvCategorias);
            this.Controls.Add(lblNombre);
            this.Controls.Add(txtNombre);
            this.Controls.Add(btnAgregar);
            this.Controls.Add(btnEditar);
            this.Controls.Add(btnEliminar);
        }

        // ---- Lógica ----
        private void RefrescarGrid() => dgvCategorias.Refresh();

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var nombre = (txtNombre?.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Escribe un nombre de categoría.");
                txtNombre?.Focus();
                return;
            }
            if (categorias.Any(c => c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Ya existe una categoría con ese nombre.");
                return;
            }

            categorias.Add(new Categoria { Id = nextId++, Nombre = nombre });
            txtNombre!.Clear();
            RefrescarGrid();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias?.CurrentRow?.DataBoundItem is not Categoria sel)
            {
                MessageBox.Show("Selecciona una fila.");
                return;
            }

            var nombre = (txtNombre?.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Escribe un nombre de categoría.");
                return;
            }

            if (categorias.Any(c => !ReferenceEquals(c, sel) &&
                                    c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Ya existe otra categoría con ese nombre.");
                return;
            }

            sel.Nombre = nombre;
            RefrescarGrid();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias?.CurrentRow?.DataBoundItem is not Categoria sel)
            {
                MessageBox.Show("Selecciona una fila.");
                return;
            }

            if (MessageBox.Show($"¿Eliminar '{sel.Nombre}'?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                categorias.Remove(sel);
                txtNombre!.Clear();
                RefrescarGrid();
            }
        }

        private void dgvCategorias_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCategorias?.CurrentRow?.DataBoundItem is Categoria sel)
                txtNombre!.Text = sel.Nombre;
        }
    }
}
