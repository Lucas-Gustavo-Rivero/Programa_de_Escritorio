using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio;

namespace Negocio
{
    public class ManagerCategoria: Imaganer
    {
        private List<Categoria> lista;

        public Iadmin CrearEstrategiaAlta(object seleccionado = null)
        {
            return new AdminCategoria(seleccionado as Categoria);
        }

        public bool Dependencia(object seleccionado)
        {
            Categoria cat = (Categoria)seleccionado;
            CategoriaNegocio negocio = new CategoriaNegocio();
            return negocio.ArticuloAsociado(cat.Id);
        }

        public void eliminar(object seleccionado)
        {
            Categoria cat = (Categoria)seleccionado;
            CategoriaNegocio negocio = new CategoriaNegocio();
            negocio.EliminarCategoria(cat.Id);  
        }

        public object Filtrar(string busqueda)
        {
            if (lista == null) listar();
            return lista.FindAll(x => x.Descripcion.ToUpper().Contains(busqueda.ToUpper()));
        }

        public object listar()
        {
            CategoriaNegocio negocio = new CategoriaNegocio();
            lista = negocio.Listar();
            return lista;
        }
    }
}
