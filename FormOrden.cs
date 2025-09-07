using System;
using System.ComponentModel;   // BindingList
using System.Drawing;          // Point, Size
using System.Linq;             // Any, Sum
using System.Windows.Forms;
using RestauranteApp.Models;

namespace RestauranteApp
{
    public class FormOrden : Form
    {
        // Controles (null-forgiving: se crean en InitializeComponent)
        private ComboBox cboCategoria = null!;
        private ListBox lstPlatillos = null!;
        private NumericUpDown nudCantidad = null!;
        private Button btnAgregar = null!;
        private Button btnQuitar = null!;
        private Button btnVaciar = null!;
        private DataGridView dgvDetalle = null!;
        private Label lblTotalTitulo = null!;
        private Label lblTotal = null!;

        // Datos
        private readonly BindingList<Categoria> categorias = new();
        private readonly BindingList<Platillo> platillos = new();
        private readonly BindingList<DetalleOrden> detalles = new();

        public FormOrden()
        {
            InitializeComponent();
            SeedSiHaceFalta();
            CargarFuentes();
            RecalcularTotal();
        }

        // ---------- UI ----------
        private void InitializeComponent()
        {
            // Form
            this.Text = "Órdenes";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(900, 520);
            this.Font = new Font("Segoe UI", 9F);

            // Combo Categoría
            var lblCat = new Label { Text = "Categoría:", AutoSize = true, Location = new Point(12, 15) };
            cboCategoria = new ComboBox
            {
                Location = new Point(85, 12),
                Size = new Size(220, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboCategoria.SelectedIndexChanged += (_, __) => LlenarListaPlatillos();

            // ListBox Platillos
            var lblPl = new Label { Text = "Platillos:", AutoSize = true, Location = new Point(12, 50) };
            lstPlatillos = new ListBox { Location = new Point(15, 70), Size = new Size(290, 320) };

            // Cantidad
            var lblCant = new Label { Text = "Cantidad:", AutoSize = true, Location = new Point(12, 410) };
            nudCantidad = new NumericUpDown
            {
                Location = new Point(85, 407),
                Size = new Size(80, 23),
                Minimum = 1,
                Maximum = 100,
                Value = 1
            };

            // Botones
            btnAgregar = new Button { Text = "Agregar →", Location = new Point(185, 405), Size = new Size(120, 28) };
            btnAgregar.Click += btnAgregar_Click;

            btnQuitar = new Button { Text = "← Quitar", Location = new Point(560, 405), Size = new Size(100, 28) };
            btnQuitar.Click += btnQuitar_Click;

            btnVaciar = new Button { Text = "Vaciar", Location = new Point(670, 405), Size = new Size(100, 28) };
            btnVaciar.Click += btnVaciar_Click;

            // Grid Detalle
            dgvDetalle = new DataGridView
            {
                Location = new Point(330, 12),
                Size = new Size(550, 380),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            // Columnas: Platillo, Cantidad, Precio, Subtotal
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Platillo",
                DataPropertyName = "PlatilloNombre",
                Width = 200
            });
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Cantidad",
                DataPropertyName = "Cantidad",
                Width = 80
            });
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Precio",
                DataPropertyName = "Precio",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "Q0.00" }
            });
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Subtotal",
                DataPropertyName = "Subtotal",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "Q0.00" }
            });

            // Total
            lblTotalTitulo = new Label { Text = "TOTAL:", AutoSize = true, Location = new Point(780, 445), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            lblTotal = new Label { Text = "Q0.00", AutoSize = true, Location = new Point(835, 444), Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            // Agregar controles
            this.Controls.Add(lblCat);
            this.Controls.Add(cboCategoria);
            this.Controls.Add(lblPl);
            this.Controls.Add(lstPlatillos);
            this.Controls.Add(lblCant);
            this.Controls.Add(nudCantidad);
            this.Controls.Add(btnAgregar);
            this.Controls.Add(btnQuitar);
            this.Controls.Add(btnVaciar);
            this.Controls.Add(dgvDetalle);
            this.Controls.Add(lblTotalTitulo);
            this.Controls.Add(lblTotal);
        }

        // ---------- Datos / Binding ----------
        private void SeedSiHaceFalta()
        {
            if (categorias.Count == 0)
            {
                var entradas = new Categoria { Id = 1, Nombre = "Entradas" };
                var principales = new Categoria { Id = 2, Nombre = "Principales" };
                var postres = new Categoria { Id = 3, Nombre = "Postres" };
                var bebidas = new Categoria { Id = 4, Nombre = "Bebidas" };

                categorias.Add(entradas);
                categorias.Add(principales);
                categorias.Add(postres);
                categorias.Add(bebidas);

                // Demo de platillos
                platillos.Add(new Platillo { Id = 1, Nombre = "Nachos", Categoria = entradas, Precio = 25m });
                platillos.Add(new Platillo { Id = 2, Nombre = "Hamburguesa", Categoria = principales, Precio = 48m });
                platillos.Add(new Platillo { Id = 3, Nombre = "Pollo a la plancha", Categoria = principales, Precio = 52m });
                platillos.Add(new Platillo { Id = 4, Nombre = "Cheesecake", Categoria = postres, Precio = 30m });
                platillos.Add(new Platillo { Id = 5, Nombre = "Limonada", Categoria = bebidas, Precio = 12m });
            }
        }

        private void CargarFuentes()
        {
            // Combo categorías
            cboCategoria.DataSource = categorias;
            cboCategoria.DisplayMember = "Nombre";
            cboCategoria.ValueMember = "Id";
            if (categorias.Count > 0) cboCategoria.SelectedIndex = 0;

            // Grid detalle: bind a una vista "plana" para mostrar Precio y Subtotal fácilmente
            dgvDetalle.DataSource = new BindingSource(new BindingList<DetalleFilaView>(MapearDetalleAView()), null);
            detalles.ListChanged += (_, __) =>
            {
                // Sincronizar la vista cuando cambien los detalles
                ((BindingSource)dgvDetalle.DataSource).DataSource = new BindingList<DetalleFilaView>(MapearDetalleAView());
                RecalcularTotal();
            };

            LlenarListaPlatillos();
        }

        private void LlenarListaPlatillos()
        {
            if (cboCategoria.SelectedItem is not Categoria cat) return;
            // Filtramos por categoría y mostramos por ToString (Nombre)
            lstPlatillos.DataSource = platillos.Where(p => p.Categoria.Id == cat.Id).ToList();
            lstPlatillos.DisplayMember = "Nombre";
            lstPlatillos.ValueMember = "Id";
        }

        private void RecalcularTotal()
        {
            var total = detalles.Sum(d => (d.Platillo?.Precio ?? 0m) * d.Cantidad);
            lblTotal.Text = $"Q{total:0.00}";
        }

        // ---------- Eventos ----------
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (lstPlatillos.SelectedItem is not Platillo pl)
            {
                MessageBox.Show("Seleccione un platillo.");
                return;
            }
            var cant = (int)nudCantidad.Value;
            if (cant <= 0) { MessageBox.Show("Cantidad inválida."); return; }

            // Si ya existe el platillo en el detalle, solo aumenta cantidad
            var existente = detalles.FirstOrDefault(d => d.Platillo?.Id == pl.Id);
            if (existente != null)
            {
                existente.Cantidad += cant;
                detalles.ResetBindings(); // para que notifique cambio
            }
            else
            {
                detalles.Add(new DetalleOrden { Platillo = pl, Cantidad = cant });
            }
            // Disparar el ListChanged para refrescar grid
            detalles.ResetBindings();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.CurrentRow?.DataBoundItem is not DetalleFilaView fila) { MessageBox.Show("Seleccione una fila del detalle."); return; }
            var det = detalles.FirstOrDefault(d => d.Platillo?.Id == fila.PlatilloId);
            if (det == null) return;

            if (det.Cantidad > 1)
            {
                det.Cantidad -= 1;
                detalles.ResetBindings();
            }
            else
            {
                detalles.Remove(det);
            }
        }

        private void btnVaciar_Click(object sender, EventArgs e)
        {
            if (detalles.Count == 0) return;
            if (MessageBox.Show("¿Vaciar la orden?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                detalles.Clear();
            }
        }

        // ---------- Vista auxiliar para el grid ----------
        private BindingList<DetalleFilaView> MapearDetalleAView()
        {
            return new BindingList<DetalleFilaView>(
                detalles.Select(d => new DetalleFilaView
                {
                    PlatilloId = d.Platillo?.Id ?? 0,
                    PlatilloNombre = d.Platillo?.Nombre ?? "",
                    Cantidad = d.Cantidad,
                    Precio = d.Platillo?.Precio ?? 0m,
                    Subtotal = (d.Platillo?.Precio ?? 0m) * d.Cantidad
                }).ToList()
            );
        }

        private class DetalleFilaView
        {
            public int PlatilloId { get; set; }
            public string PlatilloNombre { get; set; } = string.Empty;
            public int Cantidad { get; set; }
            public decimal Precio { get; set; }
            public decimal Subtotal { get; set; }
        }
    }
}
