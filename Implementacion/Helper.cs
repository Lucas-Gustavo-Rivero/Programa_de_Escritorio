using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace Presentacion
{
    static class Helper
    {
        public static void OcultarColumnas(DataGridView dgv, params string[] columnas)
        {
            foreach(string nombreColumna in columnas)
            {
                if(dgv.Columns.Contains(nombreColumna))
                    dgv.Columns[nombreColumna].Visible = false;
            }
        }

        public static void EstiloGrilla(DataGridView dgv)
        {
            
            Color colorFondo = Color.FromArgb(255, 255, 255); 
            Color colorTexto = Color.FromArgb(69, 90, 100);   
            Color colorCabecera = Color.FromArgb(0, 150, 136); 
            Color colorSeleccion = Color.FromArgb(178, 223, 219); 
            Color colorGrid = Color.FromArgb(224, 242, 241);   

            
            dgv.BackgroundColor = Color.White; 
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = colorGrid; 
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            
            dgv.RowsDefaultCellStyle.BackColor = colorFondo;
            dgv.RowsDefaultCellStyle.ForeColor = colorTexto;
            dgv.RowsDefaultCellStyle.SelectionBackColor = colorSeleccion;
            
            dgv.RowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(0, 77, 64);

            
            dgv.EnableHeadersVisualStyles = false; 
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 40; 

            dgv.ColumnHeadersDefaultCellStyle.BackColor = colorCabecera;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; 
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = colorCabecera;

           
            dgv.ReadOnly = true;
            dgv.AllowUserToResizeColumns = false;
            dgv.AllowUserToResizeRows = false;
        }

        public static void EstiloFormulario(Form formulario)
        {
            formulario.BackColor = Color.FromArgb(224,242,241);
            formulario.ForeColor = Color.White;

            foreach (Control control in formulario.Controls)
            {
                if(control is Label)
                {
                    control.ForeColor = Color.FromArgb(0, 150, 136);
                    control.Font = new Font("Segeo UI", 9, FontStyle.Regular);
                }
                else if(control is TextBox)
                {
                    control.BackColor = Color.White;
                    control.ForeColor= Color.Black;
                    ((TextBox)control).BorderStyle = BorderStyle.FixedSingle;
                }
                else if(control is ComboBox)
                {
                    control.BackColor = Color.White;
                    control.ForeColor= Color.Black;
                    ((ComboBox)control).FlatStyle = FlatStyle.Flat;
                }
            }
        }

        public static void HacerTarjeta(Form form)
        {
            form.FormBorderStyle = FormBorderStyle.None;
            form.StartPosition = FormStartPosition.CenterParent;

            form.Paint += (sender, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, form.ClientRectangle, Color.FromArgb(100, 100, 120), ButtonBorderStyle.Solid);
            };
            EstiloFormulario(form);
        }

        public static void CargarImagen(PictureBox pbx, string imagen)
        {
            try
            {
                pbx.Load(imagen);
            }
            catch (Exception)
            {
                string error = ConfigurationManager.AppSettings["imagen-error"];
                pbx.Load(error);
            }
        }

        public static bool SoloNumeros(string cadena)
        {
            decimal chequeo;
            return decimal.TryParse(cadena, out chequeo);
        }

        public static bool ValidarVacio(string texto)
        {
            if(string.IsNullOrWhiteSpace(texto))
            {
                return true;
            }
            return false;
        }
        public static bool TieneFilaSeleccionada(DataGridView dgv)
        {
            if(dgv.CurrentRow == null)
            {
                MessageBox.Show("No hay registros disponibles o seleccionados", "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
