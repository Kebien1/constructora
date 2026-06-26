namespace PL
{
    partial class FRMNUEVAENTREGA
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
            this.BTNGUARDAR = new System.Windows.Forms.Button();
            this.BTNREGRESAR = new System.Windows.Forms.Button();
            this.BTNFIN = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.DPTO = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.CODPROYECTO = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.PROYECTOS = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.CARGO = new System.Windows.Forms.Label();
            this.NOMBRE = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.CODTRABAJADOR = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.TRABAJADORES = new System.Windows.Forms.ComboBox();
            this.FECHAENTREGA = new System.Windows.Forms.DateTimePicker();
            this.FECHA = new System.Windows.Forms.Label();
            this.DGBAUX1 = new System.Windows.Forms.DataGridView();
            this.DGBAUXI2 = new System.Windows.Forms.DataGridView();
            this.CODENTREGA = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.STOCK = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.CODMATERIAL = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.BTNAÑADIR = new System.Windows.Forms.Button();
            this.CANTIDAD = new System.Windows.Forms.NumericUpDown();
            this.PRECIO = new System.Windows.Forms.NumericUpDown();
            this.MATERIALES = new System.Windows.Forms.ComboBox();
            this.DGVCARRITO = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.DTBAUX3 = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGBAUX1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGBAUXI2)).BeginInit();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CANTIDAD)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PRECIO)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVCARRITO)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DTBAUX3)).BeginInit();
            this.SuspendLayout();
            // 
            // BTNGUARDAR
            // 
            this.BTNGUARDAR.Location = new System.Drawing.Point(12, 12);
            this.BTNGUARDAR.Name = "BTNGUARDAR";
            this.BTNGUARDAR.Size = new System.Drawing.Size(75, 23);
            this.BTNGUARDAR.TabIndex = 0;
            this.BTNGUARDAR.Text = "GUARDAR";
            this.BTNGUARDAR.UseVisualStyleBackColor = true;
            this.BTNGUARDAR.Click += new System.EventHandler(this.BTNGUARDAR_Click);
            // 
            // BTNREGRESAR
            // 
            this.BTNREGRESAR.Location = new System.Drawing.Point(113, 12);
            this.BTNREGRESAR.Name = "BTNREGRESAR";
            this.BTNREGRESAR.Size = new System.Drawing.Size(71, 30);
            this.BTNREGRESAR.TabIndex = 1;
            this.BTNREGRESAR.Text = "REGRESAR";
            this.BTNREGRESAR.UseVisualStyleBackColor = true;
            // 
            // BTNFIN
            // 
            this.BTNFIN.Location = new System.Drawing.Point(201, 12);
            this.BTNFIN.Name = "BTNFIN";
            this.BTNFIN.Size = new System.Drawing.Size(71, 30);
            this.BTNFIN.TabIndex = 2;
            this.BTNFIN.Text = "FIN";
            this.BTNFIN.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Lime;
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.FECHAENTREGA);
            this.groupBox1.Controls.Add(this.FECHA);
            this.groupBox1.Location = new System.Drawing.Point(42, 85);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(747, 141);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "DATOS DE UNA ENTREGA";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.DPTO);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.CODPROYECTO);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.PROYECTOS);
            this.groupBox3.Location = new System.Drawing.Point(416, 19);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(261, 116);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "PROYECTO";
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // DPTO
            // 
            this.DPTO.AutoSize = true;
            this.DPTO.Location = new System.Drawing.Point(171, 91);
            this.DPTO.Name = "DPTO";
            this.DPTO.Size = new System.Drawing.Size(29, 13);
            this.DPTO.TabIndex = 5;
            this.DPTO.Text = "label";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(171, 61);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "DPTO";
            // 
            // CODPROYECTO
            // 
            this.CODPROYECTO.AutoSize = true;
            this.CODPROYECTO.Location = new System.Drawing.Point(35, 91);
            this.CODPROYECTO.Name = "CODPROYECTO";
            this.CODPROYECTO.Size = new System.Drawing.Size(29, 13);
            this.CODPROYECTO.TabIndex = 3;
            this.CODPROYECTO.Text = "label";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(35, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "CODIGO";
            // 
            // PROYECTOS
            // 
            this.PROYECTOS.FormattingEnabled = true;
            this.PROYECTOS.Location = new System.Drawing.Point(6, 19);
            this.PROYECTOS.Name = "PROYECTOS";
            this.PROYECTOS.Size = new System.Drawing.Size(188, 21);
            this.PROYECTOS.TabIndex = 1;
            this.PROYECTOS.SelectedIndexChanged += new System.EventHandler(this.PROYECTOS_SelectedIndexChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.CARGO);
            this.groupBox2.Controls.Add(this.NOMBRE);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.CODTRABAJADOR);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.TRABAJADORES);
            this.groupBox2.Location = new System.Drawing.Point(189, 19);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(221, 116);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "TRABAJADOR";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // CARGO
            // 
            this.CARGO.AutoSize = true;
            this.CARGO.Location = new System.Drawing.Point(134, 91);
            this.CARGO.Name = "CARGO";
            this.CARGO.Size = new System.Drawing.Size(29, 13);
            this.CARGO.TabIndex = 9;
            this.CARGO.Text = "label";
            // 
            // NOMBRE
            // 
            this.NOMBRE.AutoSize = true;
            this.NOMBRE.Location = new System.Drawing.Point(134, 87);
            this.NOMBRE.Name = "NOMBRE";
            this.NOMBRE.Size = new System.Drawing.Size(0, 13);
            this.NOMBRE.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(134, 61);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "CARGO";
            // 
            // CODTRABAJADOR
            // 
            this.CODTRABAJADOR.AutoSize = true;
            this.CODTRABAJADOR.Location = new System.Drawing.Point(31, 91);
            this.CODTRABAJADOR.Name = "CODTRABAJADOR";
            this.CODTRABAJADOR.Size = new System.Drawing.Size(29, 13);
            this.CODTRABAJADOR.TabIndex = 2;
            this.CODTRABAJADOR.Text = "label";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "CODIGO";
            // 
            // TRABAJADORES
            // 
            this.TRABAJADORES.FormattingEnabled = true;
            this.TRABAJADORES.Location = new System.Drawing.Point(18, 19);
            this.TRABAJADORES.Name = "TRABAJADORES";
            this.TRABAJADORES.Size = new System.Drawing.Size(98, 21);
            this.TRABAJADORES.TabIndex = 0;
            this.TRABAJADORES.SelectedIndexChanged += new System.EventHandler(this.TRABAJADORES_SelectedIndexChanged);
            // 
            // FECHAENTREGA
            // 
            this.FECHAENTREGA.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.FECHAENTREGA.Location = new System.Drawing.Point(6, 32);
            this.FECHAENTREGA.Name = "FECHAENTREGA";
            this.FECHAENTREGA.Size = new System.Drawing.Size(108, 20);
            this.FECHAENTREGA.TabIndex = 1;
            // 
            // FECHA
            // 
            this.FECHA.AutoSize = true;
            this.FECHA.Location = new System.Drawing.Point(17, 16);
            this.FECHA.Name = "FECHA";
            this.FECHA.Size = new System.Drawing.Size(97, 13);
            this.FECHA.TabIndex = 0;
            this.FECHA.Text = "FECHA ENTREGA";
            // 
            // DGBAUX1
            // 
            this.DGBAUX1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGBAUX1.Location = new System.Drawing.Point(301, 12);
            this.DGBAUX1.Name = "DGBAUX1";
            this.DGBAUX1.Size = new System.Drawing.Size(125, 30);
            this.DGBAUX1.TabIndex = 4;
            this.DGBAUX1.Visible = false;
            // 
            // DGBAUXI2
            // 
            this.DGBAUXI2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGBAUXI2.Location = new System.Drawing.Point(447, 12);
            this.DGBAUXI2.Name = "DGBAUXI2";
            this.DGBAUXI2.Size = new System.Drawing.Size(125, 30);
            this.DGBAUXI2.TabIndex = 5;
            this.DGBAUXI2.Visible = false;
            // 
            // CODENTREGA
            // 
            this.CODENTREGA.AutoSize = true;
            this.CODENTREGA.Location = new System.Drawing.Point(283, 59);
            this.CODENTREGA.Name = "CODENTREGA";
            this.CODENTREGA.Size = new System.Drawing.Size(49, 13);
            this.CODENTREGA.TabIndex = 6;
            this.CODENTREGA.Text = "CODIGO";
            // 
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.groupBox4.Controls.Add(this.STOCK);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Controls.Add(this.CODMATERIAL);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Controls.Add(this.BTNAÑADIR);
            this.groupBox4.Controls.Add(this.CANTIDAD);
            this.groupBox4.Controls.Add(this.PRECIO);
            this.groupBox4.Controls.Add(this.MATERIALES);
            this.groupBox4.Location = new System.Drawing.Point(42, 250);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(746, 99);
            this.groupBox4.TabIndex = 7;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "MATERIAL DE ENTREGA";
            // 
            // STOCK
            // 
            this.STOCK.AutoSize = true;
            this.STOCK.Location = new System.Drawing.Point(99, 73);
            this.STOCK.Name = "STOCK";
            this.STOCK.Size = new System.Drawing.Size(29, 13);
            this.STOCK.TabIndex = 10;
            this.STOCK.Text = "label";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(27, 73);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(43, 13);
            this.label8.TabIndex = 9;
            this.label8.Text = "STOCK";
            // 
            // CODMATERIAL
            // 
            this.CODMATERIAL.AutoSize = true;
            this.CODMATERIAL.Location = new System.Drawing.Point(217, 54);
            this.CODMATERIAL.Name = "CODMATERIAL";
            this.CODMATERIAL.Size = new System.Drawing.Size(29, 13);
            this.CODMATERIAL.TabIndex = 8;
            this.CODMATERIAL.Text = "label";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(203, 31);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(87, 13);
            this.label7.TabIndex = 7;
            this.label7.Text = "COD MATERIAL";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(467, 31);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 13);
            this.label6.TabIndex = 6;
            this.label6.Text = "PRECIO";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(362, 31);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "CANTIDAD";
            // 
            // BTNAÑADIR
            // 
            this.BTNAÑADIR.Location = new System.Drawing.Point(626, 45);
            this.BTNAÑADIR.Name = "BTNAÑADIR";
            this.BTNAÑADIR.Size = new System.Drawing.Size(71, 30);
            this.BTNAÑADIR.TabIndex = 4;
            this.BTNAÑADIR.Text = "AÑADIR";
            this.BTNAÑADIR.UseVisualStyleBackColor = true;
            this.BTNAÑADIR.Click += new System.EventHandler(this.BTNAÑADIR_Click);
            // 
            // CANTIDAD
            // 
            this.CANTIDAD.Location = new System.Drawing.Point(349, 52);
            this.CANTIDAD.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.CANTIDAD.Name = "CANTIDAD";
            this.CANTIDAD.Size = new System.Drawing.Size(101, 20);
            this.CANTIDAD.TabIndex = 3;
            // 
            // PRECIO
            // 
            this.PRECIO.Location = new System.Drawing.Point(470, 52);
            this.PRECIO.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.PRECIO.Name = "PRECIO";
            this.PRECIO.Size = new System.Drawing.Size(101, 20);
            this.PRECIO.TabIndex = 2;
            // 
            // MATERIALES
            // 
            this.MATERIALES.FormattingEnabled = true;
            this.MATERIALES.Location = new System.Drawing.Point(20, 31);
            this.MATERIALES.Name = "MATERIALES";
            this.MATERIALES.Size = new System.Drawing.Size(98, 21);
            this.MATERIALES.TabIndex = 1;
            this.MATERIALES.SelectedIndexChanged += new System.EventHandler(this.MATERIALES_SelectedIndexChanged);
            // 
            // DGVCARRITO
            // 
            this.DGVCARRITO.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVCARRITO.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5});
            this.DGVCARRITO.Location = new System.Drawing.Point(48, 378);
            this.DGVCARRITO.Name = "DGVCARRITO";
            this.DGVCARRITO.Size = new System.Drawing.Size(740, 102);
            this.DGVCARRITO.TabIndex = 8;
            this.DGVCARRITO.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVCARRITO_CellClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "CODENTREGA";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "CODIGOMATERIAL";
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "CANTIDAD";
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.HeaderText = "PRECIO";
            this.Column4.Name = "Column4";
            // 
            // Column5
            // 
            this.Column5.HeaderText = "ELIMINAR";
            this.Column5.Name = "Column5";
            // 
            // DTBAUX3
            // 
            this.DTBAUX3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DTBAUX3.Location = new System.Drawing.Point(578, 12);
            this.DTBAUX3.Name = "DTBAUX3";
            this.DTBAUX3.Size = new System.Drawing.Size(125, 30);
            this.DTBAUX3.TabIndex = 9;
            this.DTBAUX3.Visible = false;
            // 
            // FRMNUEVAENTREGA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 507);
            this.Controls.Add(this.DTBAUX3);
            this.Controls.Add(this.DGVCARRITO);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.CODENTREGA);
            this.Controls.Add(this.DGBAUXI2);
            this.Controls.Add(this.DGBAUX1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.BTNFIN);
            this.Controls.Add(this.BTNREGRESAR);
            this.Controls.Add(this.BTNGUARDAR);
            this.Name = "FRMNUEVAENTREGA";
            this.Text = "FRMNUEVAENTREGA";
            this.Load += new System.EventHandler(this.FRMNUEVAENTREGA_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGBAUX1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGBAUXI2)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CANTIDAD)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PRECIO)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVCARRITO)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DTBAUX3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BTNGUARDAR;
        private System.Windows.Forms.Button BTNREGRESAR;
        private System.Windows.Forms.Button BTNFIN;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox PROYECTOS;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox TRABAJADORES;
        private System.Windows.Forms.DateTimePicker FECHAENTREGA;
        private System.Windows.Forms.Label FECHA;
        private System.Windows.Forms.Label CODPROYECTO;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label CODTRABAJADOR;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView DGBAUX1;
        private System.Windows.Forms.DataGridView DGBAUXI2;
        private System.Windows.Forms.Label CODENTREGA;
        private System.Windows.Forms.Label NOMBRE;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label DPTO;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label CARGO;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label CODMATERIAL;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button BTNAÑADIR;
        private System.Windows.Forms.NumericUpDown CANTIDAD;
        private System.Windows.Forms.NumericUpDown PRECIO;
        private System.Windows.Forms.ComboBox MATERIALES;
        private System.Windows.Forms.DataGridView DGVCARRITO;
        private System.Windows.Forms.Label STOCK;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewButtonColumn Column5;
        private System.Windows.Forms.DataGridView DTBAUX3;
    }
}