using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public interface Iadmin
    {
        string ObtenerNombre();
        bool Existe(string nombre);
        void Guardar(string nombre);
        string TituloLabel();
    }
}
