using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public interface Imaganer
    {
        object listar();
        void eliminar(object seleccionado);
        bool Dependencia(object seleccionado);
        object Filtrar(string busqueda);
        Iadmin CrearEstrategiaAlta(object seleccionado = null);
    }
}
