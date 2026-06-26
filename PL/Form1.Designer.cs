namespace PL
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
            this.BTNNUEVA = new System.Windows.Forms.Button();
            this.DGBMAESTRO = new System.Windows.Forms.DataGridView();
            this.DGBDETALLE = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.DGBMAESTRO)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGBDETALLE)).BeginInit();
            this.SuspendLayout();
            // 
            // BTNNUEVA
            // 
            this.BTNNUEVA.Location = new System.Drawing.Point(318, 40);
            this.BTNNUEVA.Name = "BTNNUEVA";
            this.BTNNUEVA.Size = new System.Drawing.Size(106, 38);
            this.BTNNUEVA.TabIndex = 0;
            this.BTNNUEVA.Text = "NUEVA ENTREGA";
            this.BTNNUEVA.UseVisualStyleBackColor = true;
            this.BTNNUEVA.Click += new System.EventHandler(this.BTNNUEVA_Click);
            // 
            // DGBMAESTRO
            // 
            this.DGBMAESTRO.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGBMAESTRO.Location = new System.Drawing.Point(196, 90);
            this.DGBMAESTRO.Name = "DGBMAESTRO";
            this.DGBMAESTRO.Size = new System.Drawing.Size(525, 171);
            this.DGBMAESTRO.TabIndex = 1;
            this.DGBMAESTRO.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGBMAESTRO_CellClick);
            // 
            // DGBDETALLE
            // 
            this.DGBDETALLE.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGBDETALLE.Location = new System.Drawing.Point(196, 267);
            this.DGBDETALLE.Name = "DGBDETALLE";
            this.DGBDETALLE.Size = new System.Drawing.Size(525, 171);
            this.DGBDETALLE.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.DGBDETALLE);
            this.Controls.Add(this.DGBMAESTRO);
            this.Controls.Add(this.BTNNUEVA);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Activated += new System.EventHandler(this.Form1_Activated);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGBMAESTRO)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGBDETALLE)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button BTNNUEVA;
        private System.Windows.Forms.DataGridView DGBMAESTRO;
        private System.Windows.Forms.DataGridView DGBDETALLE;
    }
}

