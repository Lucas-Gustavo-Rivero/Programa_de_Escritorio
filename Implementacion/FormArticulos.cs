using Dominio;
using Negocio;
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
    public partial class FormArticulos : Form
    {
        private List<Articulo> listaArticulo;
        public FormArticulos()
        {
            InitializeComponent();
        }

        private void FormArticulos_Load(object sender, EventArgs e)
        {
            Cargar();
            cbxCampo.Items.Add("Nombre");
            cbxCampo.Items.Add("Marca");
            cbxCampo.Items.Add("Precio");
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Alta alta = new Alta();
            alta.ShowDialog();
            Cargar();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if(!Helper.TieneFilaSeleccionada(dgvArticulo))
            {
                return;
            }
            Articulo seleccionado;
            seleccionado = (Articulo)dgvArticulo.CurrentRow.DataBoundItem;
            Alta alta = new Alta(seleccionado);
            alta.ShowDialog();
            Cargar();
        }

        private void Cargar()
        {
            ArticuloNegocio negocio = new ArticuloNegocio();
            try
            {
                listaArticulo = negocio.Listar();
                if(listaArticulo == null)
                {
                    listaArticulo = new List<Articulo>();
                }
                dgvArticulo.DataSource = listaArticulo;
                
                
                Helper.OcultarColumnas(dgvArticulo, "Id", "Descripcion", "UrlImagen");
                dgvArticulo.Columns["Precio"].DefaultCellStyle.Format = "C2";
                Helper.EstiloGrilla(dgvArticulo);
                
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if(!Helper.TieneFilaSeleccionada(dgvArticulo))
            {
                return;
            }
            ArticuloNegocio negocio = new ArticuloNegocio();
            Articulo eliminar;
            try
            {
                DialogResult repuesta = MessageBox.Show("¿Desea eliminar el articulo?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if(repuesta == DialogResult.Yes)
                {
                    eliminar = (Articulo)dgvArticulo.CurrentRow.DataBoundItem;
                    negocio.Eliminar(eliminar.Id);
                }
                Cargar();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void btnDetalles_Click(object sender, EventArgs e)
        {
            if(!Helper.TieneFilaSeleccionada(dgvArticulo))
            {
                return; 
            }
            Articulo seleccionado;
            seleccionado = (Articulo)dgvArticulo.CurrentRow.DataBoundItem;
            FormDetalles detalles = new FormDetalles(seleccionado);
            detalles.ShowDialog();
        }

        private void cbxCampo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbxCampo.SelectedItem != null)
            {
                string opcion = cbxCampo.SelectedItem.ToString();
                cbxCriterio.Items.Clear();
                if (opcion == "Precio")
                {
                    cbxCriterio.Items.Add("Mayor a");
                    cbxCriterio.Items.Add("Menor a");
                    cbxCriterio.Items.Add("Igual a");
                }
                else
                {
                    cbxCriterio.Items.Add("Empieza con");
                    cbxCriterio.Items.Add("Termina con");
                    cbxCriterio.Items.Add("Contiene");
                }
                cbxCriterio.SelectedIndex = 0;
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            ArticuloNegocio negocio = new ArticuloNegocio();
            try
            {
                string error = ValidarFiltro();
                if(!string.IsNullOrEmpty(error))
                {
                    MessageBox.Show(error);
                    return;
                }
                string campo = cbxCampo.SelectedItem.ToString();
                string criterio = cbxCriterio.SelectedItem.ToString();
                string filtro = txtFiltro.Text;
                dgvArticulo.DataSource = negocio.Filtrar(campo, criterio, filtro);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            cbxCampo.SelectedIndex = -1;
            txtFiltro.Clear();
            cbxCriterio.Items.Clear();
            Cargar();
        }

        private void txtFiltro_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Enter)
            {
                btnBuscar_Click(sender, e);
                e.Handled = true;
            }
        }
        private string ValidarFiltro()
        {
            if(cbxCampo.SelectedIndex < 0)
            {
                return "Por favor, seleccione un campo.";
            }
            if (string.IsNullOrEmpty(txtFiltro.Text))
            {
                return "El campo filtro no puede estar vacio, por favor escriba lo qué desea buscar.";
            }
            if (cbxCampo.SelectedItem.ToString() == "Precio")
            {
                if(!Helper.SoloNumeros(txtFiltro.Text))
                {
                    return "Para el campo Precio solo se admiten números.";
                }
            }
            return "";
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
