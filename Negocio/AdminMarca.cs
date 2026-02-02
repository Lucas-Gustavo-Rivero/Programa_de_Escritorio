using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio;

namespace Negocio
{
    public class AdminMarca: Iadmin
    {
        private Marca _marca;

        public AdminMarca(Marca marca = null)
        {
            _marca = marca ?? new Marca();
        }

        public string ObtenerNombre()
        {
            return _marca.Descripcion;
        }

        public bool Existe(string nombre)
        {
            MarcaNegocio negocio = new MarcaNegocio();
            return negocio.ExisteMarca(nombre, _marca.Id);
        }

        public void Guardar(string nombre)
        {
            MarcaNegocio negocio = new MarcaNegocio();
            _marca.Descripcion = nombre;
            if(_marca.Id != 0)
            {
                negocio.ModificarMarca(_marca);
            }
            else
            {
                negocio.AgregarMarca(_marca);
            }
        }
        public string TituloLabel()
        {
            return "Marca:";
        }
    }
}
