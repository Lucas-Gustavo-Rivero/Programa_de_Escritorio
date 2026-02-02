using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Negocio;
using Dominio;

namespace Implementacion
{
    public partial class Form1 : Form
    {
        private Form ventanaActiva = null;
        private Color colorNormal = Color.FromArgb(0,150,136);
        private Color colorActivo = Color.FromArgb(0, 105, 92);
        private Color colorHover = Color.FromArgb(38, 166, 154);
        public Form1()
        {
            InitializeComponent();
        }

        private void ActualizarContador()
        {
            ArticuloNegocio negocioArticulo = new ArticuloNegocio();
            MarcaNegocio negocioMarca = new MarcaNegocio();
            CategoriaNegocio negocioCategoria = new CategoriaNegocio();
            try
            {
                int totalArticulos = negocioArticulo.Listar().Count;
                int totalMarcas = negocioMarca.Listar().Count;
                int totalCategoria = negocioCategoria.Listar().Count;

                lblResultadoArticulo.Text = totalArticulos.ToString();
                lblResultadoMarca.Text = totalMarcas.ToString();
                lblResultadoCategoria.Text = totalCategoria.ToString();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            ActualizarContador();
        }
        private void ActivarBoton(Button botonActivado)
        {
            ResetearBotone();
            botonActivado.BackColor = colorActivo;
            botonActivado.FlatAppearance.MouseOverBackColor = colorActivo;
        }
        private void ResetearBotone()
        {
           btnArticulo.BackColor= colorNormal;
           btnMarcas.BackColor= colorNormal;
           btnCategoria.BackColor= colorNormal;
           btnArticulo.FlatAppearance.MouseOverBackColor = colorHover;
           btnMarcas.FlatAppearance.MouseOverBackColor = colorHover;
           btnCategoria.FlatAppearance.MouseOverBackColor = colorHover;
        }
        private void mostrarPanel(bool estado)
        {
            panelCantidadArticulos.Visible = estado;
            panelCategiruaCantidad.Visible = estado;
            paneslMarcasCantidad.Visible = estado;
        }

        private void AbrirForms(Form ventana)
        {
            if (ventanaActiva != null)
                ventanaActiva.Close();
            mostrarPanel(false);
            ventanaActiva = ventana;
            ventana.TopLevel = false;
            ventana.FormBorderStyle = FormBorderStyle.None;
            ventana.Dock = DockStyle.Fill;
            panelVentana.Controls.Add(ventana);
            panelVentana.Tag = ventana;
            ventana.BringToFront();
            ventana.FormClosed += new FormClosedEventHandler(CerrarForms);
            ventana.Show();
        }

        private void btnArticulo_Click(object sender, EventArgs e)
        {
            FormArticulos articulo = new FormArticulos();
            ActivarBoton(btnArticulo);
            AbrirForms(articulo);
        }

        private void btnMarcas_Click(object sender, EventArgs e)
        {
            Imaganer manager = new ManagerMarca();
            FormMarcas form = new FormMarcas(manager);
            AbrirForms(form);
            ActivarBoton(btnMarcas);
        }

        private void btnCategoria_Click(object sender, EventArgs e)
        {
            Imaganer manager = new ManagerCategoria();
            FormMarcas form = new FormMarcas(manager);
            AbrirForms(form);
            ActivarBoton(btnCategoria);
        }

        private void CerrarForms(object sender, FormClosedEventArgs e)
        {
            mostrarPanel(true);
            ResetearBotone();
            ventanaActiva = null;
            ActualizarContador();
        }
    }
}
