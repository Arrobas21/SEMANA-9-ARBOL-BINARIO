namespace Arbol_Binario_sm2
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtnom = new System.Windows.Forms.TextBox();
            this.btninsertar = new System.Windows.Forms.Button();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.btnrecorrido = new System.Windows.Forms.Button();
            this.txtpos = new System.Windows.Forms.TextBox();
            this.txtin = new System.Windows.Forms.TextBox();
            this.txtpre = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(245, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(268, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Arbol Binario de Búsqueda";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ingrese número:";
            // 
            // txtnom
            // 
            this.txtnom.Location = new System.Drawing.Point(116, 39);
            this.txtnom.Name = "txtnom";
            this.txtnom.Size = new System.Drawing.Size(221, 20);
            this.txtnom.TabIndex = 2;
            // 
            // btninsertar
            // 
            this.btninsertar.Location = new System.Drawing.Point(21, 84);
            this.btninsertar.Name = "btninsertar";
            this.btninsertar.Size = new System.Drawing.Size(75, 23);
            this.btninsertar.TabIndex = 3;
            this.btninsertar.Text = "Insertar";
            this.btninsertar.UseVisualStyleBackColor = true;
            this.btninsertar.Click += new System.EventHandler(this.btninsertar_Click);
            // 
            // treeView1
            // 
            this.treeView1.Location = new System.Drawing.Point(116, 84);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(221, 232);
            this.treeView1.TabIndex = 4;
            // 
            // btnrecorrido
            // 
            this.btnrecorrido.Location = new System.Drawing.Point(21, 279);
            this.btnrecorrido.Name = "btnrecorrido";
            this.btnrecorrido.Size = new System.Drawing.Size(75, 23);
            this.btnrecorrido.TabIndex = 5;
            this.btnrecorrido.Text = "Recorrido";
            this.btnrecorrido.UseVisualStyleBackColor = true;
            this.btnrecorrido.Click += new System.EventHandler(this.btnrecorrido_Click);
            // 
            // txtpos
            // 
            this.txtpos.Location = new System.Drawing.Point(87, 421);
            this.txtpos.Name = "txtpos";
            this.txtpos.Size = new System.Drawing.Size(221, 20);
            this.txtpos.TabIndex = 6;
            // 
            // txtin
            // 
            this.txtin.Location = new System.Drawing.Point(85, 384);
            this.txtin.Name = "txtin";
            this.txtin.Size = new System.Drawing.Size(221, 20);
            this.txtin.TabIndex = 7;
            // 
            // txtpre
            // 
            this.txtpre.Location = new System.Drawing.Point(85, 340);
            this.txtpre.Name = "txtpre";
            this.txtpre.Size = new System.Drawing.Size(221, 20);
            this.txtpre.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(27, 343);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "PreOrden";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(27, 384);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "InOrden";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(27, 421);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "PosOrden";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 461);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtpre);
            this.Controls.Add(this.txtin);
            this.Controls.Add(this.txtpos);
            this.Controls.Add(this.btnrecorrido);
            this.Controls.Add(this.treeView1);
            this.Controls.Add(this.btninsertar);
            this.Controls.Add(this.txtnom);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtnom;
        private System.Windows.Forms.Button btninsertar;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.Button btnrecorrido;
        private System.Windows.Forms.TextBox txtpos;
        private System.Windows.Forms.TextBox txtin;
        private System.Windows.Forms.TextBox txtpre;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}

