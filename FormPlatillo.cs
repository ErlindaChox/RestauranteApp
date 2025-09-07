using System;
using System.ComponentModel;   // BindingList
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RestauranteApp.Models;

namespace RestauranteApp
{
    public class FormPlatillo : Form
    {
        // Controles (null-forgiving porque se crean en InitializeComponent)
        private DataGridView dgvPlatillos = null!;
        private ComboBox cboCategoria = null!;
        private TextBox txtNombre = null!;
        private TextBox txtPrecio = null!;
        private Label lblCategoria = null!, lblNombre = null!, lblPrecio = null!;
        private Button btnAgregar = null!, btnEditar = null!, btnEliminar = null!;

        // Datos en memoria
        private readonly BindingList<Categoria> categorias = new();
        private readonly BindingList<Platillo> platillos = new();
        private int nextId = 1;

        public FormPlatillo()
        {
            InitializeComponent();

            // Semilla simple si no hay categorías
            if (categorias.Count == 0)
            {
                categorias.Add(new Categoria { Id = 1, Nombre = "Entradas" });
                categorias.Add(new Categoria { Id = 2, Nombre = "Principales" });
                categorias.Add(new Categoria { Id = 3, Nombre = "Postres" });
                categorias.Add(new Categoria { Id = 4, Nombre = "Bebidas" });
            }

            cboCategoria.DataSource = categorias;
            cboCategoria.DisplayMember = "Nombre";
            cboCategoria.ValueMember = "Id";

            dgvPlatillos.DataSource = platillos;
        }

        private void InitializeComponent()
        {
            this.Text = "Platillos";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(820, 480);
            this.Font = new Font("Segoe UI", 9F);

            // Grid
            dgvPlatillos = new DataGridView
            {
                Location = new Point(10, 10),
                Size = new Size(800, 300),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            dgvPlatillos.SelectionChanged += dgvPlatillos_SelectionChanged;

            // Labels
            lblCategoria = new Label { Text = "Categoría:", AutoSize = true, Location = new Point(10, 330) };
            lblNombre = new Label { Text = "Nombre:", AutoSize = true, Location = new Point(10, 365) };
            lblPrecio = new Label { Text = "Precio:", AutoSize = true, Location = new Point(10, 400) };

            // Inputs
            cboCategoria = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(90, 326), Size = new Size(220, 23) };
            txtNombre = new TextBox { Location = new Point(90, 361), Size = new Size(220, 23) };
            txtPrecio = new TextBox { Location = new Point(90, 396), Size = new Size(120, 23) };

            // Botones
            btnAgregar = new Button { Text = "Agregar", Location = new Point(360, 326), Size = new Size(100, 30) };
            btnEditar = new Button { Text = "Editar", Location = new Point(360, 362), Size = new Size(100, 30) };
            btnEliminar = new Button { Text = "Eliminar", Location = new Point(360, 398), Size = new Size(100, 30) };

            btnAgregar.Click += btnAgregar_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;

            // Agregar controles
            this.Controls.Add(dgvPlatillos);
            this.Controls.Add(lblCategoria);
            this.Controls.Add(lblNombre);
            this.Controls.Add(lblPrecio);
            this.Controls.Add(cboCategoria);
            this.Controls.Add(txtNombre);
            this.Controls.Add(txtPrecio);
            this.Controls.Add(btnAgregar);
            this.Controls.Add(btnEditar);
            this.Controls.Add(btnEliminar);
        }

        // --- Lógica ---
        private void Refrescar() => dgvPlatillos.Refresh();

        private bool TryLeerEntrada(out string nombre, out decimal precio, out Categoria categoria)
        {
            nombre = (txtNombre?.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingrese el nombre del platillo.");
                precio = 0; categoria = new Categoria(); return false;
            }

            if (!decimal.TryParse((txtPrecio?.Text ?? "0").Trim(), out precio) || precio <= 0m)
            {
                MessageBox.Show("Ingrese un precio válido (mayor que 0).");
                categoria = new Categoria(); return false;
            }

            if (cboCategoria.SelectedItem is not Categoria cat)
            {
                MessageBox.Show("Seleccione una categoría.");
                categoria = new Categoria(); return false;
            }

            categoria = cat;
            return true;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!TryLeerEntrada(out var nombre, out var precio, out var cat)) return;

            if (platillos.Any(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase) &&
                                   p.Categoria.Id == cat.Id))
            {
                MessageBox.Show("Ya existe ese platillo en esta categoría.");
                return;
            }

            platillos.Add(new Platillo { Id = nextId++, Nombre = nombre, Precio = precio, Categoria = cat });
            txtNombre!.Clear(); txtPrecio!.Clear();
            Refrescar();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvPlatillos.CurrentRow?.DataBoundItem is not Platillo sel)
            {
                MessageBox.Show("Seleccione un platillo.");
                return;
            }

            if (!TryLeerEntrada(out var nombre, out var precio, out var cat)) return;

            if (platillos.Any(p => !ReferenceEquals(p, sel) &&
                                   p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase) &&
                                   p.Categoria.Id == cat.Id))
            {
                MessageBox.Show("Ya existe otro platillo igual.");
                return;
            }

            sel.Nombre = nombre;
            sel.Precio = precio;
            sel.Categoria = cat;
            Refrescar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPlatillos.CurrentRow?.DataBoundItem is not Platillo sel)
            {
                MessageBox.Show("Seleccione un platillo.");
                return;
            }

            if (MessageBox.Show($"¿Eliminar '{sel.Nombre}'?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                platillos.Remove(sel);
                txtNombre!.Clear(); txtPrecio!.Clear();
                Refrescar();
            }
        }

        private void dgvPlatillos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPlatillos.CurrentRow?.DataBoundItem is Platillo sel)
            {
                txtNombre!.Text = sel.Nombre;
                txtPrecio!.Text = sel.Precio.ToString();
                var idx = categorias.ToList().FindIndex(c => c.Id == sel.Categoria.Id);
                if (idx >= 0) cboCategoria.SelectedIndex = idx;
            }
        }
    }
}
