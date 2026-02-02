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
    /// Modificar el nombre del formulario, por algo mas generico, lo mismo que los label etc
    public partial class FormAltaMarcas : Form
    {
        private Iadmin _gestor;

        //Constructores
        public FormAltaMarcas(Iadmin gestor)
        {
            InitializeComponent();
            _gestor = gestor;
        }
        private void FormAltaMarcas_Load(object sender, EventArgs e)
        {
            Helper.HacerTarjeta(this);
            lblGeneral.Text = _gestor.TituloLabel();
            txtGeneral.Text = _gestor.ObtenerNombre();
            if(!string.IsNullOrEmpty(txtGeneral.Text))
            {
                Text = "Modificar";
            }
            else
            {
                Text = "Agregar";
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                if (Helper.ValidarVacio(txtGeneral.Text))
                {
                    MessageBox.Show("Por favor, complete con una marca");
                    return;
                }

                if(_gestor.Existe(txtGeneral.Text))
                {
                    MessageBox.Show("Ya existe en la base de datos");
                    return;
                }

                _gestor.Guardar(txtGeneral.Text);
                Close();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }
    }
}
