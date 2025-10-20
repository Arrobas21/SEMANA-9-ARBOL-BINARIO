using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ÁRBOL_BÚSQUEDA_BINARIA
{
    class ARBOL_BB
    {
        public Nodo raíz;
        double dato = 0.0;
        public ARBOL_BB()
        {
            raíz = null;
        }
        public void Agregar_Estatura()
        {
            Nodo nuevo = new Nodo(dato);
            Console.Write("Digite estatura: ");
            dato = double.Parse(Console.ReadLine());
            nuevo.dato = dato;
            if (raíz == null) raíz = nuevo;
            else
            {
                Nodo ante = null, reco = raíz;
                while (reco!=null)
                {
                    ante = reco;
                    if (nuevo.dato < reco.dato) reco = reco.izq;
                    else reco = reco.der;
                }
                if (nuevo.dato < ante.dato) ante.izq = nuevo;
                else ante.der = nuevo;
            }
        }
        public void Buscar()
        {
            Console.Write("Digite estatura a buscar: ");
            dato = double.Parse(Console.ReadLine());
            if (Buscar1(dato) == null) Console.WriteLine("Estatura no existe");
            else Console.WriteLine("Estatura existe");
        }
        public Nodo Buscar1(double dato)
        {
            Nodo reco = raíz;
            while (reco.dato!=dato)
            {
                if (dato < reco.dato) reco = reco.izq;
                else reco = reco.der;
                if (reco == null) return null;//cuando no encuentra el dato
            }
            return reco;
        }
        private void ListadoPostOrden(Nodo reco)//I-D-R
        {
            if (reco != null)
            {
                ListadoPostOrden(reco.izq);//I
                ListadoPostOrden(reco.der);//D
                Console.Write(reco.dato+" ");//R
            }

        }
        public void ListadoPostOrden()
        {
            ListadoPostOrden(raíz);
            Console.WriteLine("");
        }
        public bool Eliminar()
        {
            Console.Write("Digite estatura a eliminar: ");
            dato = double.Parse(Console.ReadLine());
            Nodo reco = raíz;
            Nodo padre = raíz;
            bool HijoI = true;
            while (reco.dato!=dato)
            {
                padre = reco;
                if (dato < reco.dato)
                {
                    HijoI = true;
                    reco = reco.izq;
                }
                else
                {
                    HijoI = false;
                    reco = reco.der;
                }
            }
            //sin hijos
            if(reco.izq==null && reco.der == null)
            {
                if (reco == raíz) raíz = null;
                else if (HijoI) padre.izq = null;
                else padre.der = null;
            }
            //tiene hijo izq
            else if (reco.der == null)
            {
                if (reco == raíz) raíz = reco.izq;
                else if (HijoI) padre.izq = reco.izq;
                else padre.der = reco.izq;
            }
            //tiene hijo der
            else if (reco.izq == null)
            {
                if (reco == raíz) raíz = reco.der;
                else if (HijoI) padre.izq = reco.der;
                else padre.der = reco.der;
            }
            //tiene dos hijos
            else
            {
                Nodo nodoR = Obtener_nReemp(reco);
                if (reco == raíz) raíz = nodoR;
                else if (HijoI) padre.izq = nodoR;
                else padre.der = nodoR;
            }
           return true;
        }
        public Nodo Obtener_nReemp(Nodo NODOr)
        {
            Nodo padre = NODOr;
            Nodo reemp = NODOr;
            Nodo reco = NODOr.der;
            while (reco!=null)
            {
                padre = reemp;
                reemp = reco;
                reco = reco.izq;
            }
            if (reemp != NODOr.der)
            {
                padre.izq = reemp.der;
                reemp.der = NODOr.der;
            }
            Console.WriteLine("La estatura que reemplazará a la estatura a eliminar es: "+reemp.dato);
            return reemp;
        }
    }
}
