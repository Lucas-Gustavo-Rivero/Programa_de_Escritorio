using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio;

namespace Negocio
{
    public class ManagerMarca : Imaganer
    {
        private List<Marca> _listar;

        public Iadmin CrearEstrategiaAlta(object seleccionado = null)
        {
            return new AdminMarca(seleccionado as Marca);
        }

        public bool Dependencia(object seleccionado)
        {
            Marca marca = (Marca)seleccionado;
            MarcaNegocio negocio = new MarcaNegocio();
            return negocio.ArticuloAsociado(marca.Id);
        }

        public void eliminar(object seleccionado)
        {
            Marca marca = (Marca)seleccionado;
            MarcaNegocio negocio = new MarcaNegocio();
            negocio.EliminarMarca(marca.Id);
        }

        public object Filtrar(string busqueda)
        {
            if (_listar == null) listar();
            return _listar.FindAll(x => x.Descripcion.ToUpper().Contains(busqueda.ToUpper()));
        }

        public object listar()
        {
            MarcaNegocio negocio = new MarcaNegocio();
            _listar = negocio.Listar();
            return _listar;
        }
    }
}
