using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Biblioteca
{
    public partial class Biblioteca : Form
    {
        

            List<Libros> listaLibros = new List<Libros>();
            List<Usuario> listaUsuarios = new List<Usuario>();
            List<Prestamos> listaPrestamos = new List<Prestamos>();
            
        public Biblioteca()
        {
            InitializeComponent();
        }

        private void btnAgregarLibro_Click(object sender, EventArgs e)
        {
            Libros libro = new Libros()
            {
                Codigo = int.Parse(txtCodigo.Text),
                Titulo = txtTitulo.Text,
                Autor = txtAutor.Text,
                Cantidad = int.Parse(txtCantidad.Text),
                Prestamos = 0
            };

            listaLibros.Add(libro);

            dgvLibros.DataSource = null;
            dgvLibros.DataSource = listaLibros;

            txtCodigo.Clear();
            txtTitulo.Clear();
            txtAutor.Clear();
            txtCantidad.Clear();
        }
        private void btnBuscarLibro_Click(object sender, EventArgs e)
        {
            string buscar = txtBuscarLibro.Text.ToLower();

            var resultado = listaLibros.Where(l =>
                l.Titulo.ToLower().Contains(buscar) ||
                l.Autor.ToLower().Contains(buscar) ||
                l.Codigo.ToString().Contains(buscar)
            ).ToList();

            dgvLibros.DataSource = null;
            dgvLibros.DataSource = resultado;
        }

        private void btnEliminarLibro_Click(object sender, EventArgs e)
        {
            int codigo = int.Parse(txtCodigo.Text);

            var libro = listaLibros.FirstOrDefault(l => l.Codigo == codigo);

            if (libro != null)
            {
                listaLibros.Remove(libro);

                dgvLibros.DataSource = null;
                dgvLibros.DataSource = listaLibros;
            }
        }
        private void btnEditarLibro_Click(object sender, EventArgs e)
        {
            int codigo = int.Parse(txtCodigo.Text);

            var libro = listaLibros.FirstOrDefault(l => l.Codigo == codigo);

            if (libro != null)
            {
                libro.Titulo = txtTitulo.Text;
                libro.Autor = txtAutor.Text;
                libro.Cantidad = int.Parse(txtCantidad.Text);

                dgvLibros.DataSource = null;
                dgvLibros.DataSource = listaLibros;
            }
            else
            {
                MessageBox.Show("Libro no encontrado");
            }
        }

        private void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            Usuario usuario = new Usuario()
            {
                Codigo = int.Parse(txtIdUsuario.Text),
                Nombre = txtNombreUsuario.Text
            };

            listaUsuarios.Add(usuario);

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = listaUsuarios;

            txtIdUsuario.Clear();
            txtNombreUsuario.Clear();
        }

        private void btnEditarUsuario_Click(object sender, EventArgs e)
        {
            int codigo = int.Parse(txtIdUsuario.Text);

            var usuario = listaUsuarios.FirstOrDefault(u => u.Codigo == codigo);
            if (usuario != null)
                usuario.Nombre = txtNombreUsuario.Text;

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = listaUsuarios;

        }

        private void btnBuscarUsuario_Click(object sender, EventArgs e)
        {

            int codigo = int.Parse(txtIdUsuario.Text);

            var usuario = listaUsuarios.FirstOrDefault(u => u.Codigo == codigo);
            if (usuario != null)
                txtNombreUsuario.Text = usuario.Nombre;
        }

        private void btnEliminarUsuario_Click(object sender, EventArgs e)
        {
            int codigo = int.Parse(txtIdUsuario.Text);

            var usuario = listaUsuarios.FirstOrDefault(u => u.Codigo == codigo);
            if (usuario != null)
                listaUsuarios.Remove(usuario);

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = listaUsuarios;
        }

        private void btnLimpiarUsuario_Click(object sender, EventArgs e)
        {
            txtIdUsuario.Clear();
            txtNombreUsuario.Clear();
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {
          
            int idUsuario = int.Parse(txtPrestamoUsuario.Text);
            int codigoLibro = int.Parse(txtCodigoPrestamoLibro.Text);

            listaPrestamos.Add(new Prestamos
            {
                IdUsuario = idUsuario,
                CodigoLibro = codigoLibro,
                FechaPrestamo = DateTime.Now,
                Devuelto = false
            });

            dgvPrestamos.DataSource = null;
            dgvPrestamos.DataSource = listaPrestamos;

            txtPrestamoUsuario.Clear();
            txtCodigoPrestamoLibro.Clear();
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrestamoUsuario.Text) || string.IsNullOrWhiteSpace(txtCodigoPrestamoLibro.Text))
                return;

            int idUsuario = int.Parse(txtPrestamoUsuario.Text);
            int codigoLibro = int.Parse(txtCodigoPrestamoLibro.Text);

            var prestamo = listaPrestamos
                .FirstOrDefault(p => p.IdUsuario == idUsuario && p.CodigoLibro == codigoLibro && !p.Devuelto);

            if (prestamo != null)
                prestamo.Devuelto = true; 

            dgvPrestamos.DataSource = null;
            dgvPrestamos.DataSource = listaPrestamos;

            txtPrestamoUsuario.Clear();
            txtCodigoPrestamoLibro.Clear();
        }

        private void btnActualizarRanking_Click(object sender, EventArgs e)
        {
            int librosPrestados = listaPrestamos.Count(p => !p.Devuelto);
            int librosDisponibles = listaLibros.Count - librosPrestados;

            lblPrestados.Text = librosPrestados.ToString();
            lblDisponibles.Text = librosDisponibles.ToString();

            var prestamosPorLibro = listaPrestamos
                .GroupBy(p => p.CodigoLibro)
                .Select(g => new { CodigoLibro = g.Key, Cantidad = g.Count() })
                .ToList();

            if (prestamosPorLibro.Count > 0)
            {
                var maxPrestado = prestamosPorLibro.OrderByDescending(x => x.Cantidad).First();
                var minPrestado = prestamosPorLibro.OrderBy(x => x.Cantidad).First();

                var libroMax = listaLibros.FirstOrDefault(l => l.Codigo == maxPrestado.CodigoLibro);
                var libroMin = listaLibros.FirstOrDefault(l => l.Codigo == minPrestado.CodigoLibro);

                lblMasPrestados.Text = libroMax != null ? libroMax.Titulo : "-";
                lblMenosPrestados.Text = libroMin != null ? libroMin.Titulo : "-";
            }
            else
            {
                lblMasPrestados.Text = "-";
                lblMenosPrestados.Text = "-";
            }

            var top5 = prestamosPorLibro
                .OrderByDescending(x => x.Cantidad)
                .Take(5)
                .Select(x => new
                {
                    Titulo = listaLibros.FirstOrDefault(l => l.Codigo == x.CodigoLibro)?.Titulo ?? "-",
                    VecesPrestado = x.Cantidad
                }).ToList();

            dgvRanking.DataSource = null;
            dgvRanking.DataSource = top5;
        }
    }
    
}
    


 