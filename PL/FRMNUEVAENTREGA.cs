using BRL2;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PL
{
    public partial class FRMNUEVAENTREGA : Form
    {
        public FRMNUEVAENTREGA()
        {
            InitializeComponent();
        }

        CEntregas ObjEntrega = new CEntregas();


        private void FRMNUEVAENTREGA_Load(object sender, EventArgs e)
        {
            ObjEntrega.MostrarSiguienteCodigoEntrega(DGBAUX1, CODENTREGA);
            ObjEntrega.CargarTrabajadores(TRABAJADORES, DGBAUX1);
            ObjEntrega.CargarProyectos(PROYECTOS, DGBAUXI2);
            ObjEntrega.CargarMateriales(DTBAUX3, MATERIALES);
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void TRABAJADORES_SelectedIndexChanged(object sender, EventArgs e)
        {
            string NomEleg = TRABAJADORES.SelectedItem.ToString();
            ObjEntrega.MostrarDatosTrabajadores(DGBAUX1, NomEleg, CODTRABAJADOR, CARGO);
        }

        private void PROYECTOS_SelectedIndexChanged(object sender, EventArgs e)
        {
            string ProyEleg = PROYECTOS.SelectedItem.ToString();
            ObjEntrega.MostrarDatosProyectos(DGBAUXI2, ProyEleg, CODPROYECTO, DPTO);
        }

        private void MATERIALES_SelectedIndexChanged(object sender, EventArgs e)
        {
            string NomEleg = MATERIALES.SelectedItem.ToString();
            ObjEntrega.MostrarDatosMaterial(DTBAUX3, NomEleg, CODMATERIAL,
                STOCK, PRECIO);
        }

        private void BTNAÑADIR_Click(object sender, EventArgs e)
        {
            int CodEntr = Convert.ToInt32(CODENTREGA.Text);
            int CodMate = Convert.ToInt32(CODMATERIAL.Text);
            ObjEntrega.AgregarMaterial(CodEntr, CodMate, (int)CANTIDAD.Value, (int)PRECIO.Value);
            ObjEntrega.MostrarDetalle(DGVCARRITO);
        }

        private void DGVCARRITO_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 4)
            {
                var result = MessageBox.Show("¿Estás seguro de que deseas eliminar?", "Confirmar eliminación", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                    DGVCARRITO.Rows.RemoveAt(e.RowIndex);
            }
        }

        private void BTNGUARDAR_Click(object sender, EventArgs e)
        {
            int CodEnt = Convert.ToInt32(CODENTREGA.Text);
            int CodPro = Convert.ToInt32(CODPROYECTO.Text);
            int CodTra = Convert.ToInt32(CODTRABAJADOR.Text);

            ObjEntrega.GuardarEntrega(FECHAENTREGA.Value, 3, CodTra);
            //guardar DETALLE
            ObjEntrega.GuardarDetalleEntrega();
            this.Hide();
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }
    }

}
