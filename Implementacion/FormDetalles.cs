using Dominio;
using Presentacion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Implementacion
{
    public partial class FormDetalles : Form
    {
        private Articulo ArticuloDetalles;
        public FormDetalles(Articulo articulo)
        {
            this.ArticuloDetalles = articulo;
            InitializeComponent();
        }

        private void FormDetalles_Load(object sender, EventArgs e)
        {
            Helper.HacerTarjeta(this);
            lblMostrarCodigo.Text = ArticuloDetalles.Codigo;
            lblMostrarNombre.Text = ArticuloDetalles.Nombre;
            lblMostrarDescripcion.Text = ArticuloDetalles.Descripcion;
            lblMostrarMarca.Text = ArticuloDetalles.Marca.Descripcion;
            lblMostrarCategoria.Text = ArticuloDetalles.Categoria.Descripcion;
            lblMostrarPrecio.Text = ArticuloDetalles.Precio.ToString("C");
            Helper.CargarImagen(pbxImagen, ArticuloDetalles.UrlImagen);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
