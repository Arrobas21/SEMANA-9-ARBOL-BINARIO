using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Arbol_Binario_sm2
{
    internal class Arbol
    {
        public Nodo Insertar(Nodo actual, int num)
        {
            Nodo nuevo = new Nodo(num);

            if (actual == null) return nuevo;
            if (num < actual.numero) actual.izq = Insertar(actual.izq, num);
            else if (num > actual.numero) actual.der = Insertar(actual.der, num);
            else MessageBox.Show("No se permiten duplicados!");
            return actual;

        }

        public void PreOrden(Nodo actual, TextBox t)
        {
            if (actual != null)
            {
                t.Text += actual.numero.ToString() + " " ; //R
                PreOrden(actual.izq,t);//I
                PreOrden(actual.der,t);//D
            }
        }

        public void PosOrden(Nodo actual, TextBox t)
        {
            if (actual != null)
            { 
                PosOrden(actual.izq, t);//I
                PosOrden(actual.der, t);//D
                t.Text += actual.numero.ToString() + " "; //R
            }
        }
        public void InOrden(Nodo actual, TextBox t)
        {
            if (actual != null)
            {
                InOrden(actual.izq, t);//I
                t.Text += actual.numero.ToString() + " "; //R
                InOrden(actual.der, t);//D

            }
        }
        public void Mostrar (Nodo actual, TreeView tree, TreeNode tallo)
        {
            if (actual != null)
            {
                TreeNode raíz = new TreeNode(actual.numero.ToString()); //R
                if (tallo == null) tree.Nodes.Add(raíz);
                else tallo.Nodes.Add(raíz);

                Mostrar(actual.izq, tree, raíz);//I
                Mostrar(actual.der, tree, raíz);//D
            }
        }
    }
}
