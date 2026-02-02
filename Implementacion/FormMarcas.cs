using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dominio;
using Negocio;
using Presentacion;


namespace Implementacion
{
    public partial class FormMarcas : Form
    {
        private Imaganer _manager;
        public FormMarcas(Imaganer manager)
        {
            InitializeComponent();
            _manager = manager;
        }

        private void FormMarcas_Load(object sender, EventArgs e)
        {
            Cargar();
        }
        private void Cargar()
        {
            try
            {
                dgvGeneral.DataSource = _manager.listar();
                
                
                Helper.OcultarColumnas(dgvGeneral, "Id");
                Helper.EstiloGrilla(dgvGeneral);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Iadmin estrategia = _manager.CrearEstrategiaAlta(null);
            FormAltaMarcas alta = new FormAltaMarcas(estrategia);
            alta.ShowDialog();
            Cargar();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if(!Helper.TieneFilaSeleccionada(dgvGeneral))
            {
                return;
            }
            object seleccionado = dgvGeneral.CurrentRow.DataBoundItem;
            Iadmin estrategia = _manager.CrearEstrategiaAlta(seleccionado);
            FormAltaMarcas modificar = new FormAltaMarcas(estrategia);
            modificar.ShowDialog();
            Cargar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if(!Helper.TieneFilaSeleccionada(dgvGeneral))
            {
                return;
            }

            try
            {
                object seleccionado = dgvGeneral.CurrentRow.DataBoundItem;

                if(_manager.Dependencia(seleccionado))
                {
                    MessageBox.Show("No se puede eliminar esta marca porque está siendo usada por uno o más articulos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult repuesta = MessageBox.Show("¿Seguro que desea eliminar esta marca?","Eliminar marca",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
                if(repuesta == DialogResult.Yes)
                {
                    _manager.eliminar(seleccionado);
                    Cargar();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text;

            if(filtro.Length >= 2)
            {
                dgvGeneral.DataSource = _manager.Filtrar(filtro);    
            }
            else
            {
                dgvGeneral.DataSource = _manager.listar();
            }

            Helper.OcultarColumnas(dgvGeneral, "Id");
        } 
    }
}
