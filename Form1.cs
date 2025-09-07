using System;
using System.Drawing;
using System.Windows.Forms;

namespace RestauranteApp
{
    // Nota: ya NO es partial; todo está en este archivo
    public class Form1 : Form
    {
        // Controles
        private Button btnCategoria = null!;
        private Button btnPlatillos = null!;
        private Button btnOrdenes = null!;

        public Form1()
        {
            InitializeComponent(); // Ahora sí: la definimos nosotros abajo
        }

        private void InitializeComponent()
        {
            // Propiedades del Form1
            this.Text = "Restaurante - Menú Principal";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(420, 200);
            this.Font = new Font("Segoe UI", 9F);

            // Botón Categorías
            btnCategoria = new Button
            {
                Name = "btnCategoria",
                Text = "Categorías",
                Location = new Point(30, 30),
                Size = new Size(110, 40)
            };
            btnCategoria.Click += btnCategoria_Click;

            // Botón Platillos
            btnPlatillos = new Button
            {
                Name = "btnPlatillos",
                Text = "Platillos",
                Location = new Point(150, 30),
                Size = new Size(110, 40)
            };
            btnPlatillos.Click += btnPlatillos_Click;

            // Botón Órdenes
            btnOrdenes = new Button
            {
                Name = "btnOrdenes",
                Text = "Órdenes",
                Location = new Point(270, 30),
                Size = new Size(110, 40)
            };
            btnOrdenes.Click += btnOrdenes_Click;

            // Agregar controles al form
            this.Controls.Add(btnCategoria);
            this.Controls.Add(btnPlatillos);
            this.Controls.Add(btnOrdenes);
        }

        // Eventos: abren tus formularios
        private void btnCategoria_Click(object sender, EventArgs e)
        {
            using var f = new FormCategoria();
            f.ShowDialog(this);
        }

        private void btnPlatillos_Click(object sender, EventArgs e)
        {
            using var f = new FormPlatillo();
            f.ShowDialog(this);
        }

        private void btnOrdenes_Click(object sender, EventArgs e)
        {
            using var f = new FormOrden();
            f.ShowDialog(this);
        }
    }
}
