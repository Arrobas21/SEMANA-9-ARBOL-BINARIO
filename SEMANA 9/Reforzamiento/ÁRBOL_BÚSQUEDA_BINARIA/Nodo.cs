using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ÁRBOL_BÚSQUEDA_BINARIA
{
    class Nodo
    {
        public double dato;
        public Nodo izq;
        public Nodo der;
        public Nodo(double dato)
        {
            this.dato = dato;
            izq = null;
            der = null;
        }
    }
}
