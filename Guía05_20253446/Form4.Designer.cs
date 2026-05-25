namespace Guía05_20253446
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtLibro = new System.Windows.Forms.TextBox();
            this.btnIngresarL = new System.Windows.Forms.Button();
            this.btnLimpiarL = new System.Windows.Forms.Button();
            this.btnVolverL = new System.Windows.Forms.Button();
            this.btnEliminarL = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(374, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "LIBROS";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(111, 117);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(117, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nombre del Libro :";
            // 
            // txtLibro
            // 
            this.txtLibro.Location = new System.Drawing.Point(269, 116);
            this.txtLibro.Name = "txtLibro";
            this.txtLibro.Size = new System.Drawing.Size(291, 20);
            this.txtLibro.TabIndex = 2;
            // 
            // btnIngresarL
            // 
            this.btnIngresarL.Location = new System.Drawing.Point(77, 238);
            this.btnIngresarL.Name = "btnIngresarL";
            this.btnIngresarL.Size = new System.Drawing.Size(167, 42);
            this.btnIngresarL.TabIndex = 3;
            this.btnIngresarL.Text = "INGRESAR";
            this.btnIngresarL.UseVisualStyleBackColor = true;
            this.btnIngresarL.Click += new System.EventHandler(this.btnIngresarL_Click);
            // 
            // btnLimpiarL
            // 
            this.btnLimpiarL.Location = new System.Drawing.Point(301, 238);
            this.btnLimpiarL.Name = "btnLimpiarL";
            this.btnLimpiarL.Size = new System.Drawing.Size(167, 42);
            this.btnLimpiarL.TabIndex = 4;
            this.btnLimpiarL.Text = "LIMPIAR";
            this.btnLimpiarL.UseVisualStyleBackColor = true;
            this.btnLimpiarL.Click += new System.EventHandler(this.btnLimpiarL_Click);
            // 
            // btnVolverL
            // 
            this.btnVolverL.Location = new System.Drawing.Point(521, 238);
            this.btnVolverL.Name = "btnVolverL";
            this.btnVolverL.Size = new System.Drawing.Size(167, 42);
            this.btnVolverL.TabIndex = 5;
            this.btnVolverL.Text = "VOLVER";
            this.btnVolverL.UseVisualStyleBackColor = true;
            this.btnVolverL.Click += new System.EventHandler(this.btnVolverL_Click);
            // 
            // btnEliminarL
            // 
            this.btnEliminarL.Location = new System.Drawing.Point(524, 353);
            this.btnEliminarL.Name = "btnEliminarL";
            this.btnEliminarL.Size = new System.Drawing.Size(164, 39);
            this.btnEliminarL.TabIndex = 6;
            this.btnEliminarL.Text = "ELIMINAR";
            this.btnEliminarL.UseVisualStyleBackColor = true;
            this.btnEliminarL.Click += new System.EventHandler(this.btnEliminarL_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnEliminarL);
            this.Controls.Add(this.btnVolverL);
            this.Controls.Add(this.btnLimpiarL);
            this.Controls.Add(this.btnIngresarL);
            this.Controls.Add(this.txtLibro);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form4";
            this.Text = "Form4";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtLibro;
        private System.Windows.Forms.Button btnIngresarL;
        private System.Windows.Forms.Button btnLimpiarL;
        private System.Windows.Forms.Button btnVolverL;
        private System.Windows.Forms.Button btnEliminarL;
    }
}