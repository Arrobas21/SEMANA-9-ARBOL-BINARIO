using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARBOL_BUSQUEDA_BINARIA
{
    class ArbolBB
    {
        public Nodo raíz;
        int dato;
        public ArbolBB()
        {
            raíz = null;
        }
        public void Insertar()//20-15-30
        {
            Nodo nuevo = new Nodo(dato);
            Console.Write("Digite edad: ");
            dato = int.Parse(Console.ReadLine());//30
            nuevo.dato = dato;
            if (raíz == null) raíz = nuevo;
            else
            {
                Nodo ante = null, reco = raíz;//20
                while (reco!=null)
                {
                    ante = reco;//20
                    if (nuevo.dato < reco.dato) reco = reco.izq;
                    else reco = reco.der;//n
                }
                if (nuevo.dato < ante.dato) ante.izq = nuevo;
                else ante.der = nuevo;
            }
        }
        private void PreOrden(Nodo reco)//R-I-D
        {
            if (reco!=null)
            {
                Console.Write(reco.dato+" ");//R
                PreOrden(reco.izq);
                PreOrden(reco.der);
            }
        }
        public void PreOrden()
        {
            PreOrden(raíz);
            Console.WriteLine("");
        }
        public void Buscar()//envía mensaje
        {
            Console.Write("Digite edad a buscar: ");
            dato = int.Parse(Console.ReadLine());//30
            if (Buscar1(dato) == null) Console.WriteLine("La edad no existe");
            else Console.WriteLine("La edad existe");
        }
        public Nodo Buscar1(int dato)//buscar el dato
        {
            Nodo reco = raíz;
            while (reco.dato!=dato)
            {
                if (dato < reco.dato) reco = reco.izq;
                else reco = reco.der;
                if (reco == null) return null;//cuando no encuentra
            }
            return reco;
        }
        public bool Eliminar()
        {
            Console.Write("Digite edad a eliminar: ");
            dato = int.Parse(Console.ReadLine());
            Nodo reco = raíz;
            Nodo padre = raíz;
            bool HijoI = true;
            while (reco.dato != dato)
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
            if (reco.izq == null && reco.der == null)
            {
                if (reco == raíz) raíz = null;
                else if (HijoI) padre.izq = null;
                else padre.der = null;
            }
            //tiene hijo izquierdo
            else if (reco.der == null)
            {
                if (reco == raíz) raíz = reco.izq;
                else if (HijoI) padre.izq = reco.izq;
                else padre.der = reco.izq;
            }
            //tiene hijo derecho
            else if (reco.izq == null)
            {
                if (reco == raíz) raíz = reco.der;
                else if (HijoI) padre.izq = reco.der;
                else padre.der = reco.der;
            }
            //tiene dos hijos
            else
            {
                Nodo reemp = Obtener_nReemp(reco);
                if (reco == raíz) raíz = reemp;
                else if (HijoI) padre.izq = reemp;
                else padre.der = reemp;
            }
            return true;
        }
        public Nodo Obtener_nReemp(Nodo NODOr)
        {
            Nodo padre = NODOr;
            Nodo reemp = NODOr;
            Nodo reco = NODOr.der;
            while (reco != null)
            {
                padre = reemp;
                reemp = reco;
                reco = reco.izq;
            }
            if (reemp!=NODOr.der)
            {
                padre.izq = reemp.der;
                reemp.der = NODOr.der;
            }
            Console.WriteLine("\nla edad que reemplazará a la edad elimindad es: "+reemp.dato);
            return reemp;
        }
    }
}
