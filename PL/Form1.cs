using BRL2;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        CEntregas ObjEnt= new CEntregas();
        private void Form1_Load(object sender, EventArgs e)
        {
            ObjEnt.MostrarEntregas(DGBMAESTRO);
            ObjEnt.MostrarDetalleEntregas(DGBDETALLE);
        }

        private void DGBMAESTRO_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int Fila = e.RowIndex;
            ObjEnt.MostrarDetallePorEntrega(Convert.ToInt32(DGBMAESTRO[0, Fila].Value), DGBDETALLE);
        }

        private void BTNNUEVA_Click(object sender, EventArgs e)
        {
            FRMNUEVAENTREGA frm = new FRMNUEVAENTREGA();
            frm.ShowDialog();

        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            ObjEnt.MostrarEntregas(DGBMAESTRO);
            ObjEnt.MostrarDetalleEntregas(DGBDETALLE);
        }
    }
    
}

