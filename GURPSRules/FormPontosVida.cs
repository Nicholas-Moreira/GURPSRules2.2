using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class FormPontosVida : Form
    {
        public decimal pv { get; private set; }
        public FormPontosVida()
        {
            InitializeComponent();

            DataTable dt = new DataTable();
            dt.Columns.Add("Peso", typeof(string));
            dt.Columns.Add("Não Vivo/ Máquina", typeof(string));
            dt.Columns.Add("Homogêneo/ Difuso", typeof(string));

            double[] pesos = { 0.008, 0.062, 0.25, 0.5, 1, 1.5, 2.5, 4, 5.5, 8, 13.5, 21, 32, 45.5, 62.5, 108, 171, 256, 365, 500 };
            double[] pvn = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 12, 14, 16, 18, 20, 24, 28, 32, 36, 40 };
            double[] pvh = { 2, 4, 6, 8, 10, 12, 14, 16, 18, 20, 24, 28, 32, 36, 40, 48, 56, 64, 72, 80 };

            for (int i = 0; i < 20; i++)
            {
                DataRow newRow = dt.NewRow();

                double peso = 0;
                if (pesos[i] < 1)
                {
                    peso = pesos[i] * 1000;
                    newRow[0] = peso + " g";
                }
                else
                {
                    newRow[0] = pesos[i] + " kg";
                }
                newRow[1] = pvn[i] + " PV";
                newRow[2] = pvh[i] + " PV";

                dt.Rows.Add(newRow);
            }

            /*
            for (int i = 600; i < 10000; i+=100) // A partir daqui é invenção. O GURPS do Tiago não calcula direito isso em Kg
            {
                DataRow newRow = dt.NewRow();

                newRow[0] = i;
                newRow[1] = Math.Floor(6 * Math.Pow(i, 1.0 / 3.0));
                newRow[2] = Math.Floor(12 * Math.Pow(i, 1.0 / 3.0));

                dt.Rows.Add(newRow);
            }
            */
            dgv.DataSource = dt;
        }

        private void dgv_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (Convert.ToInt16(e.RowIndex) % 2 == 0)
            {
                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 224, 192);
            }
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex > 0)
            {
                DataGridViewRow row = dgv.Rows[e.RowIndex];
                pv = Convert.ToDecimal(row.Cells[e.ColumnIndex].Value.ToString().Replace(" PV", ""));
                DialogResult = DialogResult.OK;
            }
        }
    }
}
