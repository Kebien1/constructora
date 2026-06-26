using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BRL2
{
    public class CEntregas :DAL.CAcceso
    {
        #region "ATRIBUTOS" 
        struct TProducto
        {
            public int CodEntrega;
            public int CodMaterial;
            public int Cantidad;
            public int Precio;
        }
        TProducto[] VDetalle = new TProducto[10];
        int Vis = -1;

        #endregion 
        public void AgregarMaterial(int CodEntre, int CodMate, int Can, int Pre)
        {
            Vis++;
            VDetalle[Vis].CodEntrega = CodEntre;
            VDetalle[Vis].CodMaterial = CodMate;
            VDetalle[Vis].Cantidad = Can;
            VDetalle[Vis].Precio = Pre;
        }
        public void MostrarDetalle(DataGridView Dgv)
        {
            Dgv.RowCount = Vis + 1;
            for (int V = 0; V <= Vis; V++)
            {
                Dgv[0, V].Value = VDetalle[V].CodEntrega;
                Dgv[1, V].Value = VDetalle[V].CodMaterial;
                Dgv[2, V].Value = VDetalle[V].Cantidad;
                Dgv[3, V].Value = VDetalle[V].Precio;
            }
        }






        public void MostrarEntregas(DataGridView Dgv)
        {
            Dgv.DataSource = TraerDataTable("SpMostrarEntregas");
        }

        public void MostrarDetallePorEntrega(int Cod, DataGridView Dgv)
        {
            Object[] P = new object[] { Cod };
            Dgv.DataSource = TraerDataTable("SPMostrarDetallePorEntrega", P);
        }

        public void MostrarDetalleEntregas(DataGridView Dgv)
        {
            Dgv.DataSource = TraerDataTable("SpMostrarDetalleEntrega");
        }
        public void MostrarSiguienteCodigoEntrega(DataGridView Dgv, Label Cod)
        {
            Dgv.DataSource = TraerDataTable("SPSiguienteCodigoEntrega");
            if (string.IsNullOrEmpty(Dgv[0, 0].Value.ToString()))
                Cod.Text = "1";
            else
                Cod.Text = (Convert.ToInt32(Dgv[0, 0].Value) + 1).ToString();

        }
        public void CargarTrabajadores(ComboBox Trabajadores, DataGridView Dgv)
        {
            Dgv.DataSource = TraerDataTable("SPDatosTrabajadores");

            Trabajadores.Items.Clear();
            for (int V = 0; V < Dgv.RowCount - 1; V++)
                Trabajadores.Items.Add(Dgv[1, V].Value);
        }

        public void CargarProyectos(ComboBox Proyectos, DataGridView Dgv)
        {
            Dgv.DataSource = TraerDataTable("SpDatosProyectos");

            Proyectos.Items.Clear();
            for (int V = 0; V < Dgv.RowCount - 1; V++)
                Proyectos.Items.Add(Dgv[1, V].Value);
        }
        public void MostrarDatosTrabajadores(DataGridView Dgv, string Nom, Label CodTrab, Label Cargo)
        {
            for (int V = 0; V < Dgv.RowCount - 1; V++)
                if (Dgv[1, V].Value.ToString() == Nom)
                {
                    CodTrab.Text = Dgv[0, V].Value.ToString();
                    //Nom.Text = Dgv[2, V].Value.ToString();
                    Cargo.Text = Dgv[2, V].Value.ToString();
                    break;
                }
        }

        public void MostrarDatosProyectos(DataGridView Dgv,
                    string Nom, Label CodProy, Label Dpto)
        {
            for (int V = 0; V < Dgv.RowCount - 1; V++)
                if (Dgv[1, V].Value.ToString() == Nom)
                {
                    CodProy.Text = Dgv[0, V].Value.ToString();
                    //Nom.Text = Dgv[2, V].Value.ToString();
                    Dpto.Text = Dgv[2, V].Value.ToString();
                    break;
                }
        }

        public void CargarMateriales(DataGridView Dgv, ComboBox Materiales)
        {
            Dgv.DataSource = TraerDataTable("SPDatosMateriales");
            Materiales.Items.Clear();
            for (int V = 0; V < Dgv.RowCount - 1; V++)
                Materiales.Items.Add(Dgv[1, V].Value);
        }

        public void MostrarDatosMaterial(DataGridView Dgv, string Nom, Label Cod,
            Label Stock, NumericUpDown Pre)
        {
            for (int V = 0; V < Dgv.RowCount - 1; V++)
                if (Dgv[1, V].Value.ToString() == Nom)
                {
                    Cod.Text = Dgv[0, V].Value.ToString();
                    Stock.Text = Dgv[2, V].Value.ToString();
                    Pre.Value = Convert.ToDecimal(Dgv[3, V].Value);
                    break;
                }
        }


        public void GuardarEntrega(DateTime Fec,  int CodProy,int CodTrab)
        {
            object[] P = new object[3];
            P[0] = Fec;
            P[1] = CodProy;
            P[2] = CodTrab;
            Ejecutar("SPInsertarEntrega", P);
        }

        public void GuardarDetalleEntrega()
        {
            object[] P = new object[4];
            for (int V = 0; V <= Vis; V++)
            {
                P[0] = VDetalle[V].CodEntrega;
                P[1] = VDetalle[V].CodMaterial;
                P[2] = VDetalle[V].Cantidad;
                P[3] = VDetalle[V].Precio;

                Ejecutar("SPInsertaDetalleEntrega", P);

                object[] Para = new object[2];
                Para[0] = VDetalle[V].CodMaterial;
                Para[1] = VDetalle[V].Cantidad;
                Ejecutar("SPActualizaStockMaterial", Para);
            }
            Vis = -1;
        }






    }
}
