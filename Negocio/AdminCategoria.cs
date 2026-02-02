using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio;

namespace Negocio
{
    public class AdminCategoria : Iadmin
    {
        private Categoria _categoria;

        public AdminCategoria(Categoria categoria = null)
        {
            _categoria = categoria ?? new Categoria();
        }

        public bool Existe(string nombre)
        {
            CategoriaNegocio negocio = new CategoriaNegocio();
            return negocio.ExisteCategoria(nombre, _categoria.Id);
        }

        public void Guardar(string nombre)
        {
            CategoriaNegocio negocio = new CategoriaNegocio();
            _categoria.Descripcion = nombre;
            if(_categoria.Id != 0)
            {
                negocio.ModificarCategoria(_categoria);
            }
            else
            {
                negocio.AgregarCategoria(_categoria);
            }
        }
        public string TituloLabel()
        {
            return "Categoría:";
        }

        public string ObtenerNombre()
        {
            return _categoria.Descripcion;
        }
    }
}
