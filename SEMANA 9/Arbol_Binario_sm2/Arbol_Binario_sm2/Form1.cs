using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Arbol_Binario_sm2
{
    public partial class Form1 : Form
    {
        Arbol a = new Arbol();
        Nodo raíz;
        public Form1()
        {
            InitializeComponent();
        }       
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btninsertar_Click(object sender, EventArgs e)
        {
            try
            {
                if (raíz == null) raíz = a.Insertar(null, int.Parse(txtnom.Text));
                else a.Insertar(raíz, int.Parse(txtnom.Text));
                txtnom.Clear();
                treeView1.Nodes.Clear();
                a.Mostrar(raíz, treeView1, null);
                treeView1.ExpandAll();//para expandir el árbol
            }
            catch (Exception)
            {
                MessageBox.Show("Solo se permiten números enteros válidos");
            }
        }

        private void btnrecorrido_Click(object sender, EventArgs e)
        {
            txtpre.Clear();
            txtin.Clear();
            txtpos.Clear();
            a.PreOrden(raíz, txtpre);
            a.InOrden(raíz, txtin);
            a.PosOrden(raíz, txtpos);
        }
    }
}
