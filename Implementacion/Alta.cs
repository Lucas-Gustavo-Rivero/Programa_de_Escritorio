using Dominio;
using Negocio;
using Presentacion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Implementacion
{
    public partial class Alta : Form
    {
        private Articulo articulo = null;
        private OpenFileDialog archivo = null;
        public Alta()
        {
            InitializeComponent();
        }

        public Alta(Articulo articulo)
        {
            this.articulo = articulo;
            InitializeComponent();
            Text = "Modificar";
        }
        private void Alta_Load(object sender, EventArgs e)
        {
            MarcaNegocio marca = new MarcaNegocio();
            CategoriaNegocio categoria = new CategoriaNegocio();

            try
            {
                Helper.HacerTarjeta(this);
                cbxMarca.DataSource = marca.Listar();
                cbxCategoria.DataSource = categoria.Listar();
                cbxMarca.ValueMember = "Id";
                cbxMarca.DisplayMember = "Descripcion";
                cbxCategoria.ValueMember = "Id";
                cbxCategoria.DisplayMember = "Descripcion";

                if(articulo != null)
                {
                    txtNombre.Text = articulo.Nombre;
                    txtCodigo.Text = articulo.Codigo;
                    txtDescripcion.Text = articulo.Descripcion;
                    txtPrecio.Text = articulo.Precio.ToString();
                    txtUrlImagen.Text = articulo.UrlImagen;
                    Helper.CargarImagen(pbxImagen,articulo.UrlImagen);
                    cbxCategoria.SelectedValue = articulo.Categoria.Id;
                    cbxMarca.SelectedValue = articulo.Marca.Id;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            ArticuloNegocio negocio = new ArticuloNegocio();

            try
            {
                string error = ValidarAlta();
                if(!string.IsNullOrEmpty(error))
                {
                    MessageBox.Show(error, "Error de validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idActual = (articulo != null) ? articulo.Id : 0;

                if(negocio.ExisteCodigo(txtCodigo.Text, idActual))
                {
                    MessageBox.Show("El codigo que se ingreso ya existe en la base de datos");
                    return;
                }

                if(articulo == null)
                {
                    articulo = new Articulo();
                }
                articulo.Codigo = txtCodigo.Text.Trim();
                articulo.Nombre = txtNombre.Text.Trim();
                articulo.Descripcion = txtDescripcion.Text.Trim();
                articulo.Marca = (Marca)cbxMarca.SelectedItem; 
                articulo.Categoria = (Categoria)cbxCategoria.SelectedItem;
                articulo.Precio = decimal.Parse(txtPrecio.Text);

                if (archivo != null && !(txtUrlImagen.Text.ToUpper().Contains("HTTP")))
                {
                    string rutaBase = AppDomain.CurrentDomain.BaseDirectory;
                    string carpetaImagen = Path.Combine(rutaBase, ConfigurationManager.AppSettings["Carpeta-Imagen"]);

                    if (!Directory.Exists(carpetaImagen))
                    {
                        Directory.CreateDirectory(carpetaImagen);
                    }
                    string nombreArchivo = "img-" + DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + archivo.SafeFileName;
                    string destinoFinal = Path.Combine(carpetaImagen, nombreArchivo);
                    File.Copy(archivo.FileName, destinoFinal);
                    articulo.UrlImagen = destinoFinal;
                }
                else
                {
                    articulo.UrlImagen = txtUrlImagen.Text.Trim();
                }

                if (articulo.Id != 0)
                {
                    negocio.ModificarArticulo(articulo);
                }
                else
                {
                    negocio.AgregarArticulo(articulo);
                }
                
                    Close();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void txtUrlImagen_Leave(object sender, EventArgs e)
        {
            Helper.CargarImagen(pbxImagen, txtUrlImagen.Text);
        }

        private string ValidarAlta()
        {
            if(Helper.ValidarVacio(txtCodigo.Text))
            {
                return "El codigo no puede estar vacio";
            }
            if(Helper.ValidarVacio(txtNombre.Text))
            {
                return "El nombre no puede estar vacio";
            }
            if(Helper.ValidarVacio(txtPrecio.Text))
            {
                return "El precio no puede estar vacio";
            }
            if(!Helper.SoloNumeros(txtPrecio.Text))
            {
                return "Solo se permite numeros para el precio";
            }
            if(decimal.Parse(txtPrecio.Text) < 0)
            {
                return "El precio no puede ser un valor negativo";
            }
            return "";
        }

        private void btnCargarImagen_Click(object sender, EventArgs e)
        {
            archivo = new OpenFileDialog();
            archivo.Filter = "imagen|*.jpg;*.png";
            if(archivo.ShowDialog() == DialogResult.OK)
            {
                txtUrlImagen.Text = archivo.FileName;
                Helper.CargarImagen(pbxImagen,archivo.FileName);
            }
        }
    }
}
